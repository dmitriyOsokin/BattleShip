using System;
using System.Collections.Generic;
using System.Linq; 

namespace SeaBattleApp.Game
{
    /// <summary>Хранит поле одной стороны и проверяет правила расстановки и выстрелов.</summary>
    public sealed class GameBoard
    {
        private static readonly Random Random = new Random();

        /// <summary>Количество клеток по одной стороне поля.</summary>
        public int Size { get; }

        /// <summary>Состояния клеток. Первый индекс задаёт строку, второй — столбец.</summary>
        public CellState[,] Grid { get; }

        /// <summary>Все корабли на этом поле, включая потопленные.</summary>
        public List<Ship> Ships { get; } = new List<Ship>();

        /// <summary>Длина корабля, потопленного последним выстрелом. В остальных случаях равна нулю.</summary>
        public int LastSunkLength { get; private set; }

        /// <summary>На поле 12×12 можно ставить корабли до четырёх клеток, на 17×17 — до пяти.</summary>
        public int MaxShipLength => IsLargeBoard ? 5 : 4;

        /// <summary>Сколько мин предусмотрено для выбранного размера поля.</summary>
        public int MineCapacity => IsLargeBoard ? 10 : 5;

        /// <summary>Число мин, которые сейчас есть на поле и ещё не сработали.</summary>
        public int MinesPlaced
        {
            get
            {
                int count = 0;
                // Для подсчёта важны состояния клеток, их координаты не нужны.
                foreach (CellState state in Grid)
                    if (state == CellState.Mine) count++;
                return count;
            }
        }

        /// <summary>Создаёт пустое квадратное поле выбранного размера.</summary>
        public GameBoard(int size)
        {
            if (size < 6) throw new ArgumentOutOfRangeException(nameof(size));
            Size = size;
            Grid = new CellState[size, size]; // Изначально во всех клетках находится вода.
        }

        /// <summary>Возвращает длины всех кораблей. Одно число в массиве соответствует одному кораблю.</summary>
        public int[] GetFleet() => IsLargeBoard
            ? new[] { 5, 4, 4, 3, 3, 3, 2, 2, 2, 2, 1, 1, 1, 1 } // 17×17. Каждое число задаёт длину одного корабля.
            : new[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

        /// <summary>Проверяет перед началом боя состав флота, целостность кораблей и количество мин.</summary>
        public bool IsReady(bool withMines)
        {
            // Сортируем длины, потому что игрок может ставить корабли в любом порядке.
            var lengths = Ships.Select(ship => ship.Length).OrderByDescending(length => length);
            if (!lengths.SequenceEqual(GetFleet())) return false;

            if (MinesPlaced != (withMines ? MineCapacity : 0)) return false;
            // Каждый корабль должен быть целым и занимать свои клетки на поле.
            return Ships.All(ship => ship.Hits.Count == 0 && ship.Cells.Count == ship.Length
                    && ship.Cells.All(cell => Grid[cell[0], cell[1]] == CellState.Ship));
        }

        /// <summary>Очищает клетки и список кораблей перед новой расстановкой.</summary>
        public void Clear()
        {
            Array.Clear(Grid, 0, Grid.Length); // Задаём всем клеткам первое значение перечисления — Empty.
            Ships.Clear();
            LastSunkLength = 0;
        }

        /// <summary>Проверяет, поместится ли корабль и останется ли зазор до соседних кораблей.</summary>
        public bool CanPlace(int row, int col, int length, bool horizontal)
        {
            if (length < 1 || length > MaxShipLength) return false; // Исключаем пятипалубник на поле 12×12.
            for (int i = 0; i < length; i++)
            {
                // У вертикального корабля меняется строка, у горизонтального — столбец.
                int r = row + (horizontal ? 0 : i);
                int c = col + (horizontal ? i : 0);
                if (!Inside(r, c) || Grid[r, c] != CellState.Empty) return false;
                // Проверяем соседние клетки со всех сторон, включая диагонали.
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int nr = r + dr, nc = c + dc;
                        if (Inside(nr, nc) && Grid[nr, nc] == CellState.Ship) return false;
                    }
            }
            return true;
        }

        /// <summary>Размещает корабль, только если подходят сразу все его клетки.</summary>
        public bool PlaceShip(int row, int col, int length, bool horizontal)
        {
            if (!CanPlace(row, col, length, horizontal)) return false;
            var ship = new Ship(length);
            for (int i = 0; i < length; i++)
            {
                int r = row + (horizontal ? 0 : i), c = col + (horizontal ? i : 0);
                Grid[r, c] = CellState.Ship;
                ship.Cells.Add(new[] { r, c }); // Запоминаем координаты этой палубы.
            }
            Ships.Add(ship);
            return true;
        }

        /// <summary>Подбирает расстановку для всего флота, затем добавляет мины, если они включены.</summary>
        public void AutoPlace(bool withMines)
        {
            Clear();
            // Начинаем с длинных кораблей. Для них сложнее найти свободное место.
            var fleet = GetFleet().OrderByDescending(x => x).ToArray();
            if (!PlaceFleet(fleet, 0)) throw new InvalidOperationException("Не удалось расставить флот. Попробуйте ещё раз.");
            if (withMines) PlaceMines();
        }

        /// <summary>Случайно выбирает свободные клетки для оставшихся мин.</summary>
        public void PlaceMines()
        {
            int count = MineCapacity - MinesPlaced;
            var free = new List<int[]>();
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (Grid[r, c] == CellState.Empty) free.Add(new[] { r, c });
            for (int i = 0; i < count && free.Count > 0; i++)
            {
                int pick = Random.Next(free.Count);
                var cell = free[pick];
                free.RemoveAt(pick); // Не дадим выбрать эту клетку дважды.
                Grid[cell[0], cell[1]] = CellState.Mine;
            }
        }

        /// <summary>Проверяет границы поля, наличие свободного места и лимит мин.</summary>
        public bool CanPlaceMine(int row, int col)
        {
            return Inside(row, col) && MinesPlaced < MineCapacity && Grid[row, col] == CellState.Empty;
        }

        /// <summary>Ставит одну мину в выбранную клетку. Возвращает false, если место не подходит.</summary>
        public bool PlaceMine(int row, int col)
        {
            if (!CanPlaceMine(row, col)) return false;
            Grid[row, col] = CellState.Mine;
            return true;
        }

        /// <summary>Пробует расставить корабли по очереди. Если места не хватает, меняет прошлый выбор.</summary>
        private bool PlaceFleet(int[] fleet, int index)
        {
            if (index == fleet.Length) return true; // Все корабли уже поставлены.
            int length = fleet[index];
            // Каждый вариант хранит начальную строку, столбец и направление корабля.
            var candidates = new List<Tuple<int, int, bool>>();
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    foreach (bool horizontal in new[] { true, false })
                        if (CanPlace(r, c, length, horizontal)) candidates.Add(Tuple.Create(r, c, horizontal));
            while (candidates.Count > 0)
            {
                int pick = Random.Next(candidates.Count);
                var position = candidates[pick];
                candidates.RemoveAt(pick);
                // В кортеже хранятся строка, столбец и направление корабля.
                PlaceShip(position.Item1, position.Item2, length, position.Item3);
                // Метод вызывает сам себя, чтобы поставить следующий корабль.
                if (PlaceFleet(fleet, index + 1)) return true;
                RemoveLastShip(); // Выбранное место не подошло. Пробуем другое.
            }
            return false;
        }

        /// <summary>Отменяет последний шаг расстановки и освобождает занятые им клетки.</summary>
        private void RemoveLastShip()
        {
            Ship ship = Ships[Ships.Count - 1];
            foreach (var cell in ship.Cells) Grid[cell[0], cell[1]] = CellState.Empty;
            Ships.RemoveAt(Ships.Count - 1);
        }

        /// <summary>Разрешает выбрать только клетку в пределах поля, которая ещё не открыта.</summary>
        public bool CanShoot(int row, int col)
        {
            if (!Inside(row, col)) return false;
            var state = Grid[row, col];
            // Вода, корабль и мина до первого выстрела одинаково доступны для выбора.
            return state == CellState.Empty || state == CellState.Ship || state == CellState.Mine;
        }

        /// <summary>Обновляет поле после выстрела и возвращает его результат для формы и бота.</summary>
        public string Shoot(int row, int col)
        {
            LastSunkLength = 0;
            if (!Inside(row, col)) return "invalid";
            CellState current = Grid[row, col];
            if (!CanShoot(row, col)) return "repeat";
            // Мина меняет только свою клетку. Соседей закрываем лишь у потопленного корабля.
            if (current == CellState.Mine)
            {
                Grid[row, col] = CellState.Detonated;
                return "mine";
            }
            if (current == CellState.Empty)
            {
                Grid[row, col] = CellState.Miss;
                return "miss";
            }

            // Находим корабль, в список клеток которого входит выбранная позиция.
            Ship ship = Ships.First(s => s.Cells.Any(p => p[0] == row && p[1] == col));
            // Превращаем координаты в номер. На поле 12×12 клетка B2 получит номер 1 × 12 + 1 = 13.
            ship.Hits.Add(row * Size + col);
            if (ship.IsSunk)
            {
                LastSunkLength = ship.Length; // Эту длину бот уберёт из своего списка.
                foreach (var cell in ship.Cells) Grid[cell[0], cell[1]] = CellState.Sunk;
                BlockAround(ship);
                return "sunk";
            }
            Grid[row, col] = CellState.Hit;
            return "hit";
        }

        /// <summary>Проверяет квадрат 3×3 вокруг каждой палубы, не выходя за край поля.</summary>
        private void BlockAround(Ship ship)
        {
            foreach (var cell in ship.Cells)
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int row = cell[0] + dr;
                        int col = cell[1] + dc;
                        if (!Inside(row, col)) continue;

                        var state = Grid[row, col];
                        if (state == CellState.Empty || state == CellState.Mine)
                            Grid[row, col] = CellState.Blocked;
                    }
        }

        /// <summary>Проверяет, потоплен ли весь флот. Пустое поле до расстановки не считается победой.</summary>
        public bool AllSunk() => Ships.Count > 0 && Ships.All(s => s.IsSunk);

        /// <summary>Считает корабли, у которых осталась хотя бы одна целая палуба.</summary>
        public int ShipsAfloat => Ships.Count(ship => !ship.IsSunk);

        /// <summary>Проверяет, попадают ли строка и столбец в границы массива.</summary>
        private bool Inside(int r, int c) => r >= 0 && c >= 0 && r < Size && c < Size;

        // От размера зависят длина кораблей, состав флота и лимит мин.
        private bool IsLargeBoard => Size >= 17;
    }
}
