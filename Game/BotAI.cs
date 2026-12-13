using System;
using System.Collections.Generic;
using System.Linq;

namespace SeaBattleApp.Game
{
    /// <summary>Соперник игрока. Выбирает клетки по результатам своих прошлых ходов.</summary>
    public sealed class BotAI
    {
        private static readonly Random Random = new Random();
        private readonly List<int> _remainingShips = new List<int>(); // Длины ещё не потопленных кораблей.
        private readonly HashSet<int> _hits = new HashSet<int>(); // Попадания по кораблям, которые ещё на плаву.
        // Здесь храним промахи, сработавшие мины, потопленные корабли и закрытые клетки.
        private readonly HashSet<int> _misses = new HashSet<int>();
        private int _size;

        /// <summary>Забывает прошлую партию и запоминает размер поля и длины кораблей.</summary>
        public void Reset(int size, IEnumerable<int> fleet)
        {
            _size = size;
            // Бот знает длины кораблей, но не получает их координаты.
            _remainingShips.Clear();
            _remainingShips.AddRange(fleet);
            _hits.Clear();
            _misses.Clear();
        }

        /// <summary>Возвращает строку и столбец для следующего хода или null, если клеток не осталось.</summary>
        public int[] NextShot(int level)
        {
            // Составляем список клеток, результат выстрела по которым пока неизвестен.
            var unknown = new List<int>();
            for (int i = 0; i < _size * _size; i++)
                if (!_hits.Contains(i) && !_misses.Contains(i)) unknown.Add(i);
            if (unknown.Count == 0) return null;

            // Если направление корабля уже известно, продолжаем ряд на любом уровне сложности.
            var lineTargets = GetLineTargets(unknown);
            if (lineTargets.Count > 0)
                return ChooseCell(lineTargets);

            if (level <= 0) // На лёгком уровне выбираем случайную непроверенную клетку.
                return ChooseCell(unknown);

            // Берём соседей всех попаданий. Distinct убирает повторяющиеся клетки.
            var adjacent = _hits.SelectMany(Neighbors).Where(unknown.Contains).Distinct().ToList();
            if (level == 1) // На среднем уровне сначала пробуем соседей попадания.
                return ChooseCell(adjacent.Count > 0 ? adjacent : unknown);

            return ChooseHardTarget(unknown, adjacent);
        }

        /// <summary>Оценивает, сколько вариантов расстановки проходит через каждую клетку.</summary>
        private int[] ChooseHardTarget(List<int> unknown, List<int> adjacent)
        {
            var scores = new int[_size * _size];
            foreach (int length in _remainingShips)
                for (int r = 0; r < _size; r++)
                    for (int c = 0; c < _size; c++)
                        foreach (bool horizontal in new[] { true, false })
                        {
                            var cells = new List<int>();
                            bool valid = true;
                            bool touchesHit = false;
                            for (int k = 0; k < length; k++)
                            {
                                int nr = r + (horizontal ? 0 : k), nc = c + (horizontal ? k : 0);
                                if (nr >= _size || nc >= _size) { valid = false; break; }
                                int id = nr * _size + nc; // У каждой клетки свой номер.
                                if (_misses.Contains(id)) { valid = false; break; }
                                if (_hits.Contains(id)) touchesHit = true;
                                else cells.Add(id);
                            }
                            // Если есть раненый корабль, рассматриваем варианты, которые проходят через попадание.
                            if (valid && (_hits.Count == 0 || touchesHit))
                                foreach (int id in cells) scores[id]++;
                        }

            // Чем больше возможных положений проходит через клетку, тем выше её оценка.
            int max = unknown.Max(i => scores[i]);
            var best = unknown.Where(i => scores[i] == max).ToList();
            if (_hits.Count > 0 && max == 0 && adjacent.Count > 0) best = adjacent;
            return ChooseCell(best);
        }

        /// <summary>Запоминает результат хода и исключает клетки, в которые больше не нужно стрелять.</summary>
        public void OnResult(int row, int col, string result, int sunkLength = 0)
        {
            int id = row * _size + col;
            if (row < 0 || col < 0 || row >= _size || col >= _size) return;
            if (result == "hit") _hits.Add(id);
            else if (result == "sunk")
            {
                _hits.Add(id);
                int length = sunkLength > 0 ? sunkLength : 1;
                _remainingShips.Remove(length); // Убираем только один корабль такой длины.

                // Корабли не касаются друг друга, поэтому связанные попадания относятся к одной цели.
                var shipHits = ConnectedHits(id);
                // Квадрат вокруг каждой палубы включает и саму палубу.
                foreach (int hit in shipHits)
                    _misses.UnionWith(NeighborsAndDiagonals(hit));
                _hits.ExceptWith(shipHits); // Другие раненые корабли остаются в памяти.
            }
            else if (result == "miss" || result == "mine" || result == "repeat")
                _misses.Add(id);
        }

        /// <summary>Собирает попадания, которые соприкасаются по стороне и принадлежат одному кораблю.</summary>
        private HashSet<int> ConnectedHits(int start)
        {
            var group = new HashSet<int> { start };
            // Очередь хранит клетки, соседей которых мы ещё не проверили.
            var pending = new Queue<int>();
            pending.Enqueue(start);
            while (pending.Count != 0)
                foreach (int next in Neighbors(pending.Dequeue()))
                    if (_hits.Contains(next) && group.Add(next)) pending.Enqueue(next);
            return group;
        }

        /// <summary>Находит продолжение ряда попаданий и незакрытые промежутки между ними.</summary>
        private List<int> GetLineTargets(List<int> unknown)
        {
            var ends = new HashSet<int>();
            var gaps = new HashSet<int>();
            if (_hits.Count < 2 || _remainingShips.Count == 0) return ends.ToList();

            int maxLength = _remainingShips.Max();
            var visited = new HashSet<int>();
            foreach (int first in _hits)
            {
                if (visited.Contains(first)) continue;
                var group = ConnectedHits(first);
                visited.UnionWith(group); // Эту группу больше не проверяем.
                if (group.Count < 2) continue;
                // Один шаг вправо меняет номер на 1, один шаг вниз — на ширину поля.
                int step = group.Max() - group.Min() == group.Count - 1 ? 1 : _size;
                // Проверяем оба конца найденного ряда.
                foreach (var next in new[] { group.Min() - step, group.Max() + step })
                {
                    if (!unknown.Contains(next)) continue;
                    if (step == 1 && next / _size != first / _size) continue; // Не переходим через край строки.
                    ends.Add(next);
                }
            }

            // Если попадания разделены промежутком, проверяем, может ли это быть один корабль.
            foreach (int a in _hits)
                foreach (int b in _hits)
                {
                    if (a >= b) continue;
                    int step;
                    if (a / _size == b / _size) step = 1;
                    else if (a % _size == b % _size) step = _size;
                    else continue;
                    if ((b - a) / step >= maxLength) continue;
                    var between = new List<int>();
                    for (int i = a + step; i < b; i += step)
                    {
                        // Промах между попаданиями означает, что это разные корабли.
                        if (_misses.Contains(i)) { between.Clear(); break; }
                        if (!_hits.Contains(i)) between.Add(i);
                    }
                    foreach (int cell in between)
                        if (ends.Count == 0 || ends.Contains(cell)) gaps.Add(cell);
                }
            return (gaps.Count > 0 ? gaps : ends).ToList();
        }

        /// <summary>Случайно выбирает одну клетку из непустого списка целей.</summary>
        private int[] ChooseCell(List<int> candidates)
        {
            int index = Random.Next(candidates.Count);
            return Coordinate(candidates[index]);
        }

        /// <summary>Переводит номер клетки обратно в пару из строки и столбца.</summary>
        private int[] Coordinate(int id) => new[] { id / _size, id % _size };

        /// <summary>Возвращает клетки сверху, снизу, слева и справа в пределах поля.</summary>
        private IEnumerable<int> Neighbors(int id)
        {
            // Целая часть от деления даёт строку, остаток — столбец.
            int r = id / _size, c = id % _size;
            if (r > 0) yield return id - _size;
            if (r + 1 < _size) yield return id + _size;
            if (c > 0) yield return id - 1;
            if (c + 1 < _size) yield return id + 1;
        }

        /// <summary>Возвращает саму клетку и всех её соседей, включая диагональных.</summary>
        private IEnumerable<int> NeighborsAndDiagonals(int id)
        {
            int r = id / _size, c = id % _size;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nc >= 0 && nr < _size && nc < _size) yield return nr * _size + nc;
                }
        }
    }
}
