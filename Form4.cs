using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using SeaBattleApp.Audio;
using SeaBattleApp.Game;
using SeaBattleApp.UI;

namespace SeaBattleApp
{
    /// <summary>Игровое окно. Управляет расстановкой, ходами и итогами боя.</summary>
    public partial class Form4 : Form
    {
        /// <summary>Этап партии определяет, какие кнопки и действия сейчас доступны.</summary>
        private enum Phase { Preparing, Manual, Automatic, Ready, Battle, Finished }

        private readonly BotAI _bot = new BotAI();
        private readonly List<int> _shipsLeft = new List<int>(); // Каждое число — длина одного ещё не поставленного корабля.
        // В очереди хранятся действия. Каждое вернёт true, если размещение удалось.
        private readonly Queue<Func<bool>> _steps = new Queue<Func<bool>>();
        private Phase _phase;
        private GameBoard _player;
        private GameBoard _enemy;
        private SoundService _sound;
        private Button[] _shipButtons;
        private BoardView _playerView;
        private BoardView _enemyView;
        private int _selectedLength;
        private int _shots; // Общее число выстрелов игрока и бота.
        private bool _horizontal;
        private bool _playerTurn; // true означает, что сейчас ходит игрок.
        private bool _withMines;

        /// <summary>Создаёт игровое окно по готовой разметке.</summary>
        public Form4()
        {
            InitializeComponent();
        }

        /// <summary>Подключает поля, кнопки, таймеры и музыку при открытии игры.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // В конструкторе Visual Studio не запускаем музыку, таймеры и игровую логику.
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _sound != null) return;
            SeaBattleApp.UI.ButtonSkin.Attach(this);
            _sound = new SoundService(Form1.VolumeSetting);
            _playerView = new BoardView(_playerSurface, true); // Свои корабли видны сразу.
            _enemyView = new BoardView(_enemySurface, false); // Корабли бота скрыты до потопления.
            // В массиве кнопки идут от однопалубного корабля до пятипалубного.
            _shipButtons = new[] { _ship1, _ship2, _ship3, _ship4, _ship5 };
            for (int i = 0; i < _shipButtons.Length; i++)
            {
                int length = i + 1; // Индекс начинается с нуля, длина — с единицы.
                WireButton(_shipButtons[i], () => SelectUnit(length));
            }
            WireButton(_mineButton, () => SelectUnit(0)); // Ноль обозначает выбор мины.
            WireButton(_autoPlaceButton, AutoPlace);
            WireButton(_manualPlaceButton, ManualPlace);
            WireButton(_rotateButton, Rotate);
            WireButton(_startButton, StartBattle);
            WireButton(_resetButton, ResetSetup);
            WireButton(_menuButton, Close);
            // На своём поле ставим корабли, на чужом выбираем клетку для выстрела.
            _playerView.CellClicked += PlaceAt;
            _enemyView.CellClicked += FireAt;
            _autoPlacementTimer.Tick += AutoPlaceNextStep;
            _turnTimer.Tick += AdvanceTurn;
            ResetSetup();
        }

        /// <summary>Связывает кнопку с действием и добавляет звук щелчка.</summary>
        private void WireButton(Button button, Action action)
        {
            button.Click += (s, e) =>
            {
                _sound.PlayClick();
                action(); // Выполняем действие нажатой кнопки.
            };
        }

        /// <summary>Останавливает таймеры и музыку перед возвратом в меню.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _turnTimer.Stop();
            _autoPlacementTimer.Stop();
            _sound?.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>Можно ли начать расстановку заново на этом этапе партии.</summary>
        private bool CanArrange => _phase == Phase.Preparing || _phase == Phase.Manual || _phase == Phase.Ready;

        /// <summary>Сколько мин ещё нужно поставить на своё поле.</summary>
        private int MinesLeft => _withMines ? _player.MineCapacity - _player.MinesPlaced : 0;

        /// <summary>Начинает новую партию и заранее расставляет флот противника.</summary>
        private void ResetSetup()
        {
            // При перезапуске отменяем звуки и отложенные действия прошлой партии.
            _sound?.StopShots();
            _autoPlacementTimer.Stop();
            _turnTimer.Stop();
            _steps.Clear();
            _shots = 0;
            _playerTurn = true;
            _withMines = Form1.UseMinesSetting;
            int size = Form1.BoardSizeSetting == 17 ? 17 : 12;
            _enemy = new GameBoard(size);
            _enemy.AutoPlace(_withMines); // Флот бота готов ещё до первого хода.
            _enemyView.Board = _enemy;
            PreparePlayer(Phase.Preparing);
            _status.Text = "Выбери способ расстановки флота.";
            RefreshHud();
        }

        /// <summary>Очищает своё поле и восстанавливает список кораблей для расстановки.</summary>
        private void PreparePlayer(Phase phase)
        {
            _phase = phase;
            _horizontal = true;
            _player = new GameBoard(_enemy.Size);
            _playerView.Board = _player;
            _ship5.Visible = _player.MaxShipLength == 5; // На поле 12×12 прячем эту кнопку.
            _shipsLeft.Clear();
            _shipsLeft.AddRange(_player.GetFleet());
            _selectedLength = _shipsLeft[0]; // Первым идёт самый длинный корабль.
        }

        /// <summary>Готовит расстановку и разбивает её на шаги, которые игрок увидит по очереди.</summary>
        private void AutoPlace()
        {
            if (!CanArrange) return;
            // Сначала проверяем всю расстановку на отдельном поле, затем показываем её игроку.
            var plan = new GameBoard(_player.Size);
            plan.AutoPlace(_withMines);
            PreparePlayer(Phase.Automatic);
            _steps.Clear();
            foreach (Ship ship in plan.Ships)
            {
                int row = ship.Cells[0][0], col = ship.Cells[0][1];
                int length = ship.Length;
                bool horizontal = length == 1 || row == ship.Cells[1][0]; // У горизонтального корабля все клетки в одной строке.
                // После установки убираем из списка ровно один корабль такой длины.
                _steps.Enqueue(() => _player.PlaceShip(row, col, length, horizontal) && _shipsLeft.Remove(length));
            }
            for (int r = 0; r < plan.Size; r++)
                for (int c = 0; c < plan.Size; c++)
                {
                    if (plan.Grid[r, c] != CellState.Mine) continue;
                    // Сохраняем координаты для таймера. К моменту его запуска цикл уже закончится.
                    int row = r, col = c;
                    _steps.Enqueue(() => _player.PlaceMine(row, col));
                }
            _status.Text = "Расставляем корабли…";
            RefreshHud();
            _autoPlacementTimer.Start();
        }

        /// <summary>За одно срабатывание таймера ставит один корабль или одну мину.</summary>
        private void AutoPlaceNextStep(object sender, EventArgs e)
        {
            if (_phase != Phase.Automatic) return;
            // Dequeue берёт первый шаг из очереди, Invoke выполняет его.
            if (_steps.Count == 0 || !_steps.Dequeue().Invoke())
            {
                PlacementFailed();
                return;
            }
            _playerView.Invalidate(); // Просим заново нарисовать поле.
            if (_steps.Count == 0) { CompletePlacement(); return; }
            _status.Text = _shipsLeft.Count > 0 ? "Расставляем корабли…" : "Расставляем мины…";
            RefreshHud();
        }

        /// <summary>Сбрасывает незавершённую расстановку и предлагает начать заново.</summary>
        private void PlacementFailed()
        {
            _autoPlacementTimer.Stop();
            _steps.Clear();
            PreparePlayer(Phase.Preparing);
            _status.Text = "Расстановка прервана. Выбери способ расстановки заново.";
            RefreshHud();
        }

        /// <summary>Включает ручную расстановку и выбирает самый длинный корабль.</summary>
        private void ManualPlace()
        {
            if (!CanArrange) return;
            PreparePlayer(Phase.Manual);
            SelectUnit(_selectedLength);
        }

        /// <summary>Выбирает корабль по длине. Ноль означает, что игрок выбрал мину.</summary>
        private void SelectUnit(int length)
        {
            // Игнорируем выбор, если этот вид кораблей или все мины уже расставлены.
            if (_phase != Phase.Manual || (length == 0 ? MinesLeft <= 0 : !_shipsLeft.Contains(length))) return;
            _selectedLength = length;
            _status.Text = length == 0
                ? "Поставь мину в свободную клетку своего поля."
                : $"Длина корабля в клетках — {length}. Выбери начало на своём поле.";
            RefreshHud();
        }

        /// <summary>Ставит выбранный объект в клетку, по которой щёлкнул игрок.</summary>
        private void PlaceAt(int row, int col)
        {
            if (_phase != Phase.Manual) return;
            if (_selectedLength == 0)
            {
                if (MinesLeft <= 0 || !_player.PlaceMine(row, col))
                {
                    _status.Text = "Выбери свободную клетку для мины.";
                    return;
                }
                if (MinesLeft == 0) _selectedLength = _shipsLeft.FirstOrDefault();
            }
            else
            {
                if (!_shipsLeft.Contains(_selectedLength) || !_player.PlaceShip(row, col, _selectedLength, _horizontal))
                {
                    _status.Text = "Проверь границы поля и оставь зазор между кораблями.";
                    return;
                }
                // Убираем корабль из списка только после успешной установки.
                _shipsLeft.Remove(_selectedLength);
                _selectedLength = _shipsLeft.FirstOrDefault();
            }
            _playerView.Invalidate();
            if (_shipsLeft.Count == 0 && MinesLeft == 0) CompletePlacement();
            else SelectUnit(_selectedLength);
        }

        /// <summary>Проверяет состав флота и разрешает начать бой.</summary>
        private void CompletePlacement()
        {
            _autoPlacementTimer.Stop();
            if (!_player.IsReady(_withMines)) { PlacementFailed(); return; }
            _phase = Phase.Ready;
            _status.Text = _withMines ? "Корабли и мины на местах. Начинай бой!" : "Флот готов. Начинай бой!";
            RefreshHud();
        }

        /// <summary>Меняет направление корабля, который игрок собирается поставить.</summary>
        private void Rotate()
        {
            // Мину и однопалубный корабль поворачивать бессмысленно.
            if (_phase != Phase.Manual || _selectedLength < 2) return;
            _horizontal = !_horizontal; // Меняем направление на противоположное.
            RefreshHud();
        }

        /// <summary>Клавиша R поворачивает корабль, Esc возвращает в меню.</summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.R && _phase == Phase.Manual) { Rotate(); e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.Escape) Close();
        }

        /// <summary>Проверяет оба флота, сбрасывает память бота и даёт первый ход игроку.</summary>
        private void StartBattle()
        {
            if (_phase != Phase.Ready) return;
            // Бой не начнётся, если на каком-то поле не хватает кораблей или мин.
            if (!_player.IsReady(_withMines) || !_enemy.IsReady(_withMines)) { ResetSetup(); return; }
            _phase = Phase.Battle;
            _playerTurn = true;
            _bot.Reset(_player.Size, _player.GetFleet()); // Передаём состав флота без координат.
            _status.Text = "Выбери клетку на поле противника.";
            RefreshHud();
        }

        /// <summary>Проверяет, можно ли сейчас выстрелить по выбранной клетке противника.</summary>
        private void FireAt(int row, int col)
        {
            // Пока идёт пауза между выстрелами, повторное нажатие не даёт лишний ход.
            if (_phase != Phase.Battle || !_playerTurn || _turnTimer.Enabled) return;
            if (!_enemy.CanShoot(row, col))
            {
                _status.Text = "Эта клетка уже закрыта. Выбери другую.";
                return;
            }
            ResolveShot(row, col);
        }

        /// <summary>После паузы разрешает ход игроку или выбирает клетку для хода бота.</summary>
        private void AdvanceTurn(object sender, EventArgs e)
        {
            _turnTimer.Stop();
            if (_phase != Phase.Battle) return;
            if (_playerTurn) { RefreshHud(); return; }

            // Если клетка уже закрыта, бот выбирает другую без потери хода.
            for (int tries = 0; tries < _player.Grid.Length; tries++)
            {
                int[] cell = _bot.NextShot(Form1.BotDifficultySetting);
                if (cell == null) break;
                if (_player.CanShoot(cell[0], cell[1]))
                {
                    ResolveShot(cell[0], cell[1]);
                    return;
                }
                _bot.OnResult(cell[0], cell[1], "repeat");
            }
            // Если бот не нашёл цель, берём первую доступную клетку. Скрытый флот не проверяем.
            for (int row = 0; row < _player.Size; row++)
                for (int col = 0; col < _player.Size; col++)
                    if (_player.CanShoot(row, col)) { ResolveShot(row, col); return; }
            Finish(false);
        }

        /// <summary>Обрабатывает выстрел любой стороны, проверяет победу и определяет следующий ход.</summary>
        private void ResolveShot(int row, int col)
        {
            bool byPlayer = _playerTurn; // Запоминаем стрелявшего до передачи хода.
            var target = byPlayer ? _enemy : _player; // Стреляем по полю соперника.
            var view = byPlayer ? _enemyView : _playerView; // Эффект показываем на поле цели.
            string result = target.Shoot(row, col);
            // Боту сообщаем только итог его выстрела и длину потопленного корабля.
            if (!byPlayer) _bot.OnResult(row, col, result, target.LastSunkLength);
            if (result == "repeat" || result == "invalid")
            {
                if (!byPlayer) _turnTimer.Start();
                return;
            }
            _shots++; // Считаем только действительные выстрелы.
            view.ShowShot(row, col);
            _sound.PlayShot(result);
            if (target.AllSunk()) { Finish(byPlayer); return; }

            // После попадания ход остаётся у стрелявшего. Промах или мина передают ход.
            if (result == "miss" || result == "mine") _playerTurn = !byPlayer;
            string coordinate = $"{(char)('A' + col)}{row + 1}"; // Строка 0 и столбец 0 на экране дают A1.
            string outcome;
            switch (result)
            {
                // В режиме с минами одна и та же подсказка скрывает причину взрыва.
                case "mine":
                case "hit":
                    outcome = _withMines ? "взрыв" : "попадание";
                    break;
                case "miss": outcome = "промах"; break;
                case "sunk": outcome = byPlayer ? "корабль противника потоплен" : "твой корабль потоплен"; break;
                default: outcome = "выстрел"; break;
            }
            _status.Text = (byPlayer ? "Твой выстрел" : "Выстрел бота") + $" в {coordinate} — {outcome}.";
            // Пауза зависит от того, кто стреляет следующим. Интервал задан в миллисекундах.
            _turnTimer.Interval = _playerTurn ? 1000 : 1400;
            _turnTimer.Start();
            RefreshHud();
        }

        /// <summary>Обновляет кнопки, подсказки, курсор и счётчики кораблей.</summary>
        private void RefreshHud()
        {
            bool manual = _phase == Phase.Manual;
            bool battle = _phase == Phase.Battle;
            bool finished = _phase == Phase.Finished;
            _autoPlaceButton.Enabled = _manualPlaceButton.Enabled = CanArrange;
            _rotateButton.Enabled = manual && _selectedLength > 1; // В бою кнопка поворота недоступна.
            _startButton.Enabled = _phase == Phase.Ready;
            // Передаём полю данные для подсветки будущего корабля или мины.
            _playerView.PlacementEnabled = manual;
            _playerView.PreviewLength = manual ? _selectedLength : 0;
            _playerView.PreviewMine = manual && _selectedLength == 0;
            _playerView.PreviewHorizontal = _horizontal;
            _playerView.Cursor = manual ? Cursors.Hand : Cursors.Default;
            _enemyView.Cursor = battle && _playerTurn && !_turnTimer.Enabled ? Cursors.Cross : Cursors.Default;
            _orientationLabel.Text = manual ? (_selectedLength == 0 ? "Мина" :
                _selectedLength == 1 ? "Одна клетка" : _horizontal ? "Горизонтально" : "Вертикально") : "Поворот при расстановке";
            _fleetPickerHeading.Text = battle || finished ? "КОРАБЛИ В СТРОЮ" : "ОСТАЛОСЬ РАЗМЕСТИТЬ";
            for (int i = 0; i < _shipButtons.Length; i++)
            {
                int length = i + 1;
                // До боя считаем оставшиеся для расстановки корабли, в бою — уцелевшие.
                int count = battle || finished ? _player.Ships.Count(s => s.Length == length && !s.IsSunk)
                                              : _shipsLeft.Count(x => x == length);
                var button = _shipButtons[i];
                button.Text = length > _player.MaxShipLength ? "" : length + " кл.   × " + count;
                button.Enabled = manual && count > 0;
                ButtonSkin.SetSelected(button, manual && _selectedLength == length);
            }
            _mineButton.Enabled = manual && MinesLeft > 0;
            _mineButton.Text = !_withMines ? "Без мин" : "Мины   × " + (battle || finished ? _player.MinesPlaced : MinesLeft);
            ButtonSkin.SetSelected(_mineButton, manual && _selectedLength == 0);
            ButtonSkin.SetSelected(_startButton, _phase == Phase.Ready);

            int total = _player.GetFleet().Length;
            if (battle || finished)
            {
                // Внизу окна показываем оба флота и общее число выстрелов.
                _fleetLabel.Text = $"Твой флот  {_player.ShipsAfloat}/{total}     •     Противник  {_enemy.ShipsAfloat}/{total}     •     Выстрелов  {_shots}";
                if (finished) _roundLabel.Text = "БОЙ ЗАВЕРШЁН";
                else if (!_playerTurn) _roundLabel.Text = "ХОД ПРОТИВНИКА";
                else if (_turnTimer.Enabled) _roundLabel.Text = "ПЕРЕЗАРЯДКА";
                else _roundLabel.Text = "ТВОЙ ХОД";
                _helpLabel.Text = finished ? "Итоги сражения" : "Попадание даёт ещё один выстрел";
            }
            else
            {
                _fleetLabel.Text = $"Поле  {_player.Size} × {_player.Size}     •     Корабли  {_player.Ships.Count}/{total}" +
                    (_withMines ? $"     •     Мины  {_player.MinesPlaced}/{_player.MineCapacity}" : "     •     Без мин");
                _roundLabel.Text = _phase == Phase.Ready ? "ФЛОТ ГОТОВ" :
                    _phase == Phase.Automatic ? "АВТОРАССТАНОВКА" : "ПОДГОТОВКА";
                _helpLabel.Text = manual ? "ЛКМ — разместить    •    R — повернуть" : "Корабли не должны касаться друг друга";
            }
            _playerView.Invalidate();
        }

        /// <summary>Показывает итоги и выполняет выбор игрока — новая партия или выход в меню.</summary>
        private void Finish(bool victory)
        {
            _phase = Phase.Finished;
            _turnTimer.Stop();
            _autoPlacementTimer.Stop();
            _status.Text = victory ? "Победа! Флот противника уничтожен." : "Поражение. Твой флот потоплен.";
            RefreshHud();
            Refresh(); // Обновляем поле до появления окна с итогами.
            // Передаём итоговой форме только статистику завершённого боя.
            using (var result = new Form3(victory, _shots, _player.ShipsAfloat, _enemy.ShipsAfloat))
            {
                if (result.ShowDialog(this) == DialogResult.Retry) ResetSetup();
                else Close();
            }
        }
    }
}
