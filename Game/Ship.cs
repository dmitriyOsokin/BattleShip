using System.Collections.Generic;

namespace SeaBattleApp.Game
{
    /// <summary>Хранит положение и повреждения одного корабля.</summary>
    public sealed class Ship
    {
        /// <summary>Длина корабля в клетках.</summary>
        public int Length { get; }

        /// <summary>Координаты палуб. Сначала идёт строка, затем столбец.</summary>
        public List<int[]> Cells { get; } = new List<int[]>();

        /// <summary>Номера повреждённых клеток. HashSet не хранит одинаковые номера дважды.</summary>
        public HashSet<int> Hits { get; } = new HashSet<int>();

        /// <summary>Корабль потоплен, когда повреждены все его палубы.</summary>
        public bool IsSunk => Hits.Count >= Length;

        /// <summary>Создаёт корабль заданной длины. Координаты добавит метод PlaceShip.</summary>
        public Ship(int length) => Length = length;
    }
}
