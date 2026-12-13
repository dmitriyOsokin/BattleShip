namespace SeaBattleApp.Game
{
    /// <summary>Возможные состояния одной клетки поля.</summary>
    public enum CellState
    {
        /// <summary>Свободная клетка, по которой ещё не стреляли.</summary>
        Empty,

        /// <summary>Целая палуба корабля.</summary>
        Ship,

        /// <summary>Здесь находится мина.</summary>
        Mine,

        /// <summary>Выстрел в воду.</summary>
        Miss,

        /// <summary>Повреждённая палуба. Корабль ещё на плаву.</summary>
        Hit,

        /// <summary>Клетка потопленного корабля.</summary>
        Sunk,

        /// <summary>Закрытая клетка рядом с потопленным кораблём.</summary>
        Blocked,

        /// <summary>Здесь сработала мина.</summary>
        Detonated
    }
}
