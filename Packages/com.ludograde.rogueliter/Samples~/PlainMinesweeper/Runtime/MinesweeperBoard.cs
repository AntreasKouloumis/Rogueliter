using System;
using System.Collections.Generic;

namespace LudoGrade.Rogueliter.Lab
{
    public enum BoardState
    {
        Ready,
        Playing,
        Won,
        Lost,
    }

    /// <summary>
    /// Classic Minesweeper rules with no engine types. Mines are placed on the first reveal, never on or next to that cell,
    /// from a seed, so the same seed and first click always give the same board.
    /// </summary>
    public sealed class MinesweeperBoard
    {
        private readonly bool[] _mines;
        private readonly bool[] _revealed;
        private readonly bool[] _flagged;
        private readonly ulong _seed;

        public MinesweeperBoard(int width, int height, int mineCount, ulong seed)
        {
            if (width < 3 || height < 3)
                throw new ArgumentOutOfRangeException(nameof(width), "The board needs at least 3 by 3 cells.");
            if (mineCount < 1 || mineCount > width * height - 9)
                throw new ArgumentOutOfRangeException(nameof(mineCount), "Leave room for the safe first click and its neighbours.");

            Width = width;
            Height = height;
            MineCount = mineCount;
            _seed = seed;
            _mines = new bool[width * height];
            _revealed = new bool[width * height];
            _flagged = new bool[width * height];
        }

        public int Width { get; }
        public int Height { get; }
        public int MineCount { get; }
        public BoardState State { get; private set; } = BoardState.Ready;
        public int RevealedCount { get; private set; }
        public int FlagCount { get; private set; }
        public int SafeCellCount => Width * Height - MineCount;

        public bool IsMine(int x, int y) => _mines[Index(x, y)];
        public bool IsRevealed(int x, int y) => _revealed[Index(x, y)];
        public bool IsFlagged(int x, int y) => _flagged[Index(x, y)];
        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public int AdjacentMines(int x, int y)
        {
            int count = 0;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if ((dx != 0 || dy != 0) && InBounds(x + dx, y + dy) && _mines[Index(x + dx, y + dy)])
                        count++;

            return count;
        }

        /// <summary>
        /// Reveals a cell, flooding out from cells with no adjacent mines. Returns the cells revealed in order, empty if
        /// nothing changed. Revealing a mine ends the game.
        /// </summary>
        public List<(int x, int y)> Reveal(int x, int y)
        {
            List<(int x, int y)> opened = new();
            if (!InBounds(x, y) || State == BoardState.Won || State == BoardState.Lost)
                return opened;

            int index = Index(x, y);
            if (_revealed[index] || _flagged[index])
                return opened;

            if (State == BoardState.Ready)
            {
                PlaceMines(x, y);
                State = BoardState.Playing;
            }

            if (_mines[index])
            {
                _revealed[index] = true;
                opened.Add((x, y));
                State = BoardState.Lost;
                return opened;
            }

            Queue<(int x, int y)> frontier = new();
            frontier.Enqueue((x, y));
            _revealed[index] = true;

            while (frontier.Count > 0)
            {
                (int cx, int cy) = frontier.Dequeue();
                opened.Add((cx, cy));
                RevealedCount++;

                if (AdjacentMines(cx, cy) != 0)
                    continue;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;
                        if (!InBounds(nx, ny))
                            continue;

                        int next = Index(nx, ny);
                        if (_revealed[next] || _flagged[next] || _mines[next])
                            continue;

                        _revealed[next] = true;
                        frontier.Enqueue((nx, ny));
                    }
                }
            }

            if (RevealedCount == SafeCellCount)
                State = BoardState.Won;

            return opened;
        }

        /// <summary>Toggles a flag on a hidden cell. Returns true if the cell is now flagged.</summary>
        public bool ToggleFlag(int x, int y)
        {
            if (!InBounds(x, y) || State == BoardState.Won || State == BoardState.Lost)
                return false;

            int index = Index(x, y);
            if (_revealed[index])
                return false;

            _flagged[index] = !_flagged[index];
            FlagCount += _flagged[index] ? 1 : -1;
            return _flagged[index];
        }

        private void PlaceMines(int safeX, int safeY)
        {
            List<int> candidates = new();
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    if (Math.Abs(x - safeX) > 1 || Math.Abs(y - safeY) > 1)
                        candidates.Add(Index(x, y));

            ulong state = _seed;
            for (int i = 0; i < MineCount; i++)
            {
                int pick = i + (int)(Next(ref state) % (ulong)(candidates.Count - i));
                (candidates[i], candidates[pick]) = (candidates[pick], candidates[i]);
                _mines[candidates[i]] = true;
            }
        }

        private static ulong Next(ref ulong state)
        {
            ulong z = state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        private int Index(int x, int y) => y * Width + x;
    }
}
