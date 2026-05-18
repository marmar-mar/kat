using System;
using Microsoft.Xna.Framework;

namespace CatMergeRowPaw
{
    public class MergeSystem
    {
        private readonly Random _random = new();
        public int CurrentLevel { get; private set; } = 1;
        public int TargetCatLevel { get; } = 8;
        public int MaxLevel { get; } = 5;
        public bool IsFinalLevel => CurrentLevel >= MaxLevel;

        public void StartLevel(Board board, int level)
        {
            CurrentLevel = Math.Max(1, Math.Min(level, MaxLevel));
            InitializeMergeBoard(board);
        }

        public void InitializeMergeBoard(Board board)
        {
            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    board.IsOpenCell[x, y] = IsInitialOpenCell(board, x, y);
                    board.HasSandCover[x, y] = !board.IsOpenCell[x, y];
                    if (board.IsOpenCell[x, y])
                    {
                        board.Cats[x, y] = null;
                    }
                    else
                    {
                        board.Cats[x, y] = new Cat(_random.Next(1, 4));
                    }
                }
            }
        }

        public void PrepareNextLevel(Board board)
        {
            if (CurrentLevel < MaxLevel)
            {
                StartLevel(board, CurrentLevel + 1);
            }
        }

        public bool IsLevelComplete(Board board)
        {
            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    var cat = board.Cats[x, y];
                    if (cat != null && cat.Level >= TargetCatLevel)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool IsInitialOpenCell(Board board, int x, int y)
        {
            var bottomRow = board.Height - 1;
            var secondRow = board.Height - 2;
            return y == bottomRow || (y == secondRow && x > 0 && x < board.Width - 1);
        }

        public bool AddCat(Board board, Cat cat)
        {
            var emptySlots = new System.Collections.Generic.List<Point>();
            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    if (board.Cats[x, y] == null && board.IsOpenCell[x, y])
                    {
                        emptySlots.Add(new Point(x, y));
                    }
                }
            }

            if (emptySlots.Count == 0)
            {
                return false;
            }

            var slot = emptySlots[_random.Next(emptySlots.Count)];
            board.Cats[slot.X, slot.Y] = cat;
            return true;
        }

        public bool CanMerge(Board board, Point source, Point target)
        {
            if (!board.IsInside(source.X, source.Y) || !board.IsInside(target.X, target.Y))
            {
                return false;
            }

            // Cannot merge two locked cells together, but can merge open cell with locked cell
            if (!board.IsOpenCell[source.X, source.Y] && !board.IsOpenCell[target.X, target.Y])
            {
                return false;
            }

            var sourceCat = board.Cats[source.X, source.Y];
            var targetCat = board.Cats[target.X, target.Y];
            if (sourceCat == null || targetCat == null)
            {
                return false;
            }

            return sourceCat.Level == targetCat.Level;
        }

        public bool TryMerge(Board board, Point source, Point target)
        {
            if (!CanMerge(board, source, target))
            {
                return false;
            }

            var targetCat = board.Cats[target.X, target.Y]!;
            board.Cats[source.X, source.Y] = null;
            board.Cats[target.X, target.Y] = targetCat.Upgrade();

            // Unlock target cell if it was locked
            if (!board.IsOpenCell[target.X, target.Y])
            {
                board.IsOpenCell[target.X, target.Y] = true;
            }

            ClearAdjacentSand(board, target);
            return true;
        }

        private void ClearAdjacentSand(Board board, Point center)
        {
            // Clear sand on adjacent cells (horizontally and vertically only)
            var directions = new[] { new Point(0, -1), new Point(0, 1), new Point(-1, 0), new Point(1, 0) };
            foreach (var dir in directions)
            {
                var x = center.X + dir.X;
                var y = center.Y + dir.Y;
                if (!board.IsInside(x, y))
                {
                    continue;
                }

                // Clear sand if it exists
                if (board.HasSandCover[x, y])
                {
                    board.HasSandCover[x, y] = false;
                }
            }
        }
    }
}
