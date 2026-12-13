using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SeaBattleApp.Game;

namespace SeaBattleApp.UI
{
    /// <summary>Рисует одно игровое поле и сообщает форме, по какой клетке щёлкнул игрок.</summary>
    internal sealed class BoardView
    {
        private readonly PictureBox _surface;
        private GameBoard _board;
        private Point _hoverCell = new Point(-1, -1); // Координаты −1 означают, что мышь вне сетки.
        private Point _splashCell = new Point(-1, -1); // Здесь временно показываем всплеск.
        private readonly Timer _splashTimer;

        /// <summary>Поле, которое нужно показать. При его замене убираем старую подсветку и всплеск.</summary>
        public GameBoard Board
        {
            get => _board;
            set
            {
                _splashTimer.Stop();
                _board = value;
                _hoverCell = _splashCell = new Point(-1, -1);
                Invalidate();
            }
        }

        /// <summary>Разрешено ли показывать непотопленные корабли и мины этой стороны.</summary>
        public bool RevealShips { get; }

        /// <summary>Сколько клеток подсветить для выбранного корабля.</summary>
        public int PreviewLength { get; set; }

        /// <summary>Показывать ли мину под курсором.</summary>
        public bool PreviewMine { get; set; }

        /// <summary>Расположить подсказку вдоль строки или вдоль столбца.</summary>
        public bool PreviewHorizontal { get; set; } = true;

        /// <summary>Активна ли ручная расстановка.</summary>
        public bool PlacementEnabled { get; set; }

        /// <summary>Передаёт форме номер строки и столбца при нажатии на клетку.</summary>
        public event Action<int, int> CellClicked;

        private static readonly Color Grid = Color.FromArgb(46, 94, 115);

        /// <summary>Подключает рисование и действия мыши к картинке поля из конструктора.</summary>
        public BoardView(PictureBox surface, bool revealShips)
        {
            _surface = surface;
            RevealShips = revealShips;
            // Убираем картинку из конструктора. Дальше рисуем текущее состояние партии.
            var preview = _surface.BackgroundImage;
            _surface.BackgroundImage = null;
            preview?.Dispose();
            _surface.Paint += OnPaint;
            _surface.MouseMove += OnMouseMove;
            _surface.MouseLeave += OnMouseLeave;
            _surface.MouseClick += OnMouseClick;
            _surface.SizeChanged += (sender, args) => Invalidate();
            _splashTimer = new Timer { Interval = 1000 }; // Интервал задан в миллисекундах.
            _surface.Disposed += (sender, args) => _splashTimer.Dispose();
            // По окончании таймера вместо всплеска останется маленькая точка.
            _splashTimer.Tick += (sender, args) =>
            {
                _splashTimer.Stop();
                _splashCell = new Point(-1, -1);
                Invalidate();
            };
        }

        /// <summary>Задаёт вид курсора над полем и позволяет узнать его текущее значение.</summary>
        public Cursor Cursor
        {
            get => _surface.Cursor;
            set => _surface.Cursor = value;
        }

        /// <summary>Просит Windows перерисовать поле после изменения данных.</summary>
        public void Invalidate() => _surface.Invalidate();

        /// <summary>Обновляет поле после выстрела и на одну секунду показывает всплеск при промахе.</summary>
        public void ShowShot(int row, int col)
        {
            if (Board.Grid[row, col] == CellState.Miss)
            {
                _splashTimer.Stop();
                _splashCell = new Point(col, row); // У точки X — столбец, Y — строка.
                _splashTimer.Start();
            }
            Invalidate();
        }

        /// <summary>Рисует воду, корабли, отметки выстрелов, сетку и подписи клеток.</summary>
        private void OnPaint(object sender, PaintEventArgs e)
        {
            if (Board == null) return;
            Graphics g = e.Graphics;
            g.Clear(_surface.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias; // Сглаживаем края линий и окружностей.
            int n = Board.Size;
            CalculateGridGeometry(out float cell, out float ox, out float oy);
            float side = cell * n;
            float gutter = cell * .8f; // Запас места для подписей.
            using (var sea = new LinearGradientBrush(new RectangleF(ox, oy, side, side), Color.FromArgb(10, 37, 57), Color.FromArgb(18, 69, 88), 45f))
                g.FillRectangle(sea, ox, oy, side, side);
            // Добавляем на воду пять полупрозрачных дуг.
            using (var wave = new Pen(Color.FromArgb(18, 108, 196, 205), Math.Max(1f, cell * .035f)))
                for (int i = 0; i < 5; i++)
                {
                    float y = oy + side * (i + 1) / 6f;
                    g.DrawArc(wave, ox + side * .08f, y - cell * .45f, side * .84f, cell * .9f, 185, 170);
                }
            DrawShips(g, cell, ox, oy);
            using (var font = new Font("Segoe UI", Math.Max(6f, cell * .29f), FontStyle.Bold))
            using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var gridPen = new Pen(Grid, Math.Max(1f, cell * .035f)))
            using (var blockedBrush = new SolidBrush(Color.FromArgb(43, 5, 22, 30)))
            using (var blockedDot = new SolidBrush(Color.FromArgb(95, 114, 167, 176)))
            {
                for (int r = 0; r < n; r++)
                    for (int c = 0; c < n; c++)
                    {
                        // Столбец задаёт расстояние вправо, строка — вниз от начала сетки.
                        float x = ox + c * cell, y = oy + r * cell;
                        var rect = new RectangleF(x, y, cell, cell);
                        CellState state = Board.Grid[r, c];
                        if ((r + c) % 2 == 0) // Слегка подсвечиваем клетки через одну.
                        {
                            using (var sheen = new LinearGradientBrush(rect, Color.FromArgb(13, 100, 184, 199), Color.FromArgb(2, 18, 57, 75), 90f))
                                g.FillRectangle(sheen, rect);
                        }
                        // До срабатывания видны только свои мины.
                        if (state == CellState.Mine && RevealShips)
                            GameAssets.DrawMine(g, new RectangleF(x + cell * .06f, y + cell * .06f, cell * .88f, cell * .88f));
                        else if (state == CellState.Miss)
                        {
                            if (_splashCell.X == c && _splashCell.Y == r)
                                GameAssets.DrawSplash(g, new RectangleF(x + cell * .02f, y + cell * .16f, cell * .96f, cell * .68f));
                            else
                                g.FillEllipse(Brushes.LightSteelBlue, x + cell * .43f, y + cell * .43f, cell * .14f, cell * .14f);
                        }
                        // Затемняем клетки рядом с потопленным кораблём.
                        else if (state == CellState.Blocked)
                        {
                            g.FillRectangle(blockedBrush, x + 1, y + 1, cell - 2, cell - 2);
                            g.FillEllipse(blockedDot, x + cell * .43f, y + cell * .43f, cell * .14f, cell * .14f);
                        }
                        // По картинке взрыва нельзя отличить мину от попадания в корабль.
                        else if (state == CellState.Hit || state == CellState.Detonated || state == CellState.Sunk)
                        {
                            using (var glow = new SolidBrush(Color.FromArgb(state == CellState.Sunk ? 72 : 48, 255, 82, 65)))
                                g.FillEllipse(glow, x + cell * .06f, y + cell * .06f, cell * .88f, cell * .88f);
                            GameAssets.DrawExplosion(g, new RectangleF(x + cell * .08f, y + cell * .08f, cell * .84f, cell * .84f));
                        }
                        if (_hoverCell.X == c && _hoverCell.Y == r && !PlacementEnabled)
                        {
                            using (var hover = new SolidBrush(Color.FromArgb(38, 115, 245, 220)))
                                g.FillRectangle(hover, x + 1, y + 1, cell - 2, cell - 2);
                        }
                        // Зелёный цвет означает, что корабль помещается, красный — что место занято или тесно.
                        if (PlacementEnabled && PreviewLength > 0 && IsPreviewCell(r, c))
                        {
                            using (var preview = new SolidBrush(Board.CanPlace(_hoverCell.Y, _hoverCell.X, PreviewLength, PreviewHorizontal)
                                ? Color.FromArgb(110, 52, 211, 153) : Color.FromArgb(120, 255, 95, 80)))
                                g.FillRectangle(preview, x + 1, y + 1, cell - 2, cell - 2);
                        }
                        if (PlacementEnabled && PreviewMine && _hoverCell.X == c && _hoverCell.Y == r)
                        {
                            bool canPlaceMine = Board.CanPlaceMine(r, c);
                            using (var preview = new SolidBrush(canPlaceMine
                                ? Color.FromArgb(105, 52, 211, 153)
                                : Color.FromArgb(125, 255, 95, 80)))
                                g.FillEllipse(preview, x + cell * .08f, y + cell * .08f, cell * .84f, cell * .84f);
                            if (canPlaceMine)
                                GameAssets.DrawMine(g, new RectangleF(x + cell * .12f, y + cell * .12f, cell * .76f, cell * .76f));
                        }
                        g.DrawRectangle(gridPen, x, y, cell, cell);
                    }
                for (int c = 0; c < n; c++)
                {
                    // Пишем буквы над первой строкой сетки.
                    var labelBounds = new RectangleF(ox + c * cell, oy - gutter, cell, gutter);
                    g.DrawString(ColumnLabel(c + 1), font, Brushes.LightSteelBlue, labelBounds, center);
                }
                for (int r = 0; r < n; r++)
                {
                    // Пишем номера строк слева от поля.
                    var labelBounds = new RectangleF(ox - gutter, oy + r * cell, gutter, cell);
                    g.DrawString((r + 1).ToString(), font, Brushes.LightSteelBlue, labelBounds, center);
                }
            }
            using (var border = new Pen(Color.FromArgb(55, 121, 143), 2f))
                g.DrawRectangle(border, ox, oy, side, side);
        }

        /// <summary>Рассчитывает размер клетки и положение левого верхнего угла сетки в пикселях.</summary>
        private void CalculateGridGeometry(out float cell, out float ox, out float oy)
        {
            float divisor = Board.Size + .8f;
            // Выбираем меньший размер, чтобы квадратная сетка уместилась в окне.
            cell = Math.Max(1f, Math.Min((_surface.Width - 14f) / divisor, (_surface.Height - 14f) / divisor));
            float side = cell * Board.Size;
            float gutter = cell * .8f;
            ox = (_surface.Width - side - gutter) / 2f + gutter;
            oy = (_surface.Height - side - gutter) / 2f + gutter;
        }

        /// <summary>Рисует каждый видимый корабль одной картинкой поверх всех занятых им клеток.</summary>
        private void DrawShips(Graphics graphics, float cell, float ox, float oy)
        {
            foreach (Ship ship in Board.Ships)
            {
                if (!RevealShips && !ship.IsSunk) continue; // Скрываем уцелевшие корабли бота.
                // Находим границы прямоугольника, который занимает корабль.
                int minRow = Board.Size, maxRow = -1, minCol = Board.Size, maxCol = -1;
                foreach (int[] point in ship.Cells)
                {
                    minRow = Math.Min(minRow, point[0]);
                    maxRow = Math.Max(maxRow, point[0]);
                    minCol = Math.Min(minCol, point[1]);
                    maxCol = Math.Max(maxCol, point[1]);
                }
                if (maxRow < minRow || maxCol < minCol) continue;
                bool horizontal = minRow == maxRow; // Все палубы лежат в одной строке.
                float pad = cell * .035f;
                var bounds = new RectangleF(
                    ox + minCol * cell + pad,
                    oy + minRow * cell + pad,
                    (maxCol - minCol + 1) * cell - pad * 2,
                    (maxRow - minRow + 1) * cell - pad * 2);
                // Если файл с кораблями недоступен, показываем корпус простым прямоугольником.
                if (!GameAssets.HasShipSprite(ship.Length))
                {
                    using (var fallback = new SolidBrush(Color.FromArgb(175, 184, 196, 197)))
                        graphics.FillRectangle(fallback, bounds);
                    continue;
                }
                GameAssets.DrawShip(graphics, ship.Length, bounds, horizontal);
            }
        }

        /// <summary>Переносит подсветку, когда мышь переходит в другую клетку.</summary>
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Point cell = CellAt(e.Location);
            if (cell != _hoverCell) { _hoverCell = cell; Invalidate(); }
        }

        /// <summary>Убирает подсветку, когда курсор покидает поле.</summary>
        private void OnMouseLeave(object sender, EventArgs e)
        {
            _hoverCell = new Point(-1, -1); Invalidate();
        }

        /// <summary>Передаёт координаты клетки только при нажатии левой кнопкой мыши.</summary>
        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Point cell = CellAt(e.Location);
            if (cell.X >= 0) CellClicked?.Invoke(cell.Y, cell.X); // Форма ждёт сначала строку, затем столбец.
        }

        /// <summary>Находит клетку по положению мыши. За границей сетки возвращает точку (−1, −1).</summary>
        private Point CellAt(Point p)
        {
            if (Board == null) return new Point(-1, -1);
            CalculateGridGeometry(out float cell, out float ox, out float oy);
            // Буквы и номера строк находятся за сеткой. Клик по ним игнорируем.
            if (p.X < ox || p.Y < oy || p.X >= ox + cell * Board.Size || p.Y >= oy + cell * Board.Size)
                return new Point(-1, -1);
            int c = (int)((p.X - ox) / cell), r = (int)((p.Y - oy) / cell);
            return c >= 0 && r >= 0 && c < Board.Size && r < Board.Size ? new Point(c, r) : new Point(-1, -1);
        }

        /// <summary>Проверяет, займёт ли выбранный корабль эту клетку, если поставить его под курсором.</summary>
        private bool IsPreviewCell(int r, int c)
        {
            for (int i = 0; i < PreviewLength; i++)
                if (_hoverCell.Y + (PreviewHorizontal ? 0 : i) == r && _hoverCell.X + (PreviewHorizontal ? i : 0) == c) return true;
            return false;
        }

        /// <summary>Преобразует номер столбца в букву. Первому столбцу соответствует A.</summary>
        private string ColumnLabel(int index)
        {
            string result = "";
            for (int n = index; n > 0; n = (n - 1) / 26) result = (char)('A' + (n - 1) % 26) + result;
            return result;
        }
    }
}
