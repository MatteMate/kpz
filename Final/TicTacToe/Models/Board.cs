namespace TicTacToe.Models
{
    /// <summary>
    /// Represents the game board with validation and state checking
    /// </summary>
    public class Board
    {
        private readonly CellState[,] _cells;
        public int Size { get; }

        public Board(int size = 3)
        {
            Size = size;
            _cells = new CellState[size, size];
            Clear();
        }

        /// <summary>
        /// Gets cell value at specified position
        /// </summary>
        public CellState GetCell(int row, int col)
        {
            ValidatePosition(row, col);
            return _cells[row, col];
        }

        /// <summary>
        /// Gets cell value at specified position
        /// </summary>
        public CellState GetCell(Position pos) => GetCell(pos.Row, pos.Col);

        /// <summary>
        /// Sets cell value at specified position
        /// </summary>
        public void SetCell(int row, int col, CellState value)
        {
            ValidatePosition(row, col);
            _cells[row, col] = value;
        }

        /// <summary>
        /// Sets cell value at specified position
        /// </summary>
        public void SetCell(Position pos, CellState value) => SetCell(pos.Row, pos.Col, value);

        /// <summary>
        /// Checks if a position is valid on the board
        /// </summary>
        public bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < Size && col >= 0 && col < Size;
        }

        /// <summary>
        /// Checks if a cell is empty
        /// </summary>
        public bool IsCellEmpty(int row, int col)
        {
            return IsValidPosition(row, col) && _cells[row, col] == CellState.Empty;
        }

        /// <summary>
        /// Checks if a cell is empty
        /// </summary>
        public bool IsCellEmpty(Position pos) => IsCellEmpty(pos.Row, pos.Col);

        /// <summary>
        /// Returns all empty positions on the board
        /// </summary>
        public List<Position> GetEmptyPositions()
        {
            var positions = new List<Position>();
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (_cells[row, col] == CellState.Empty)
                    {
                        positions.Add(new Position(row, col));
                    }
                }
            }
            return positions;
        }

        /// <summary>
        /// Checks if the board is full
        /// </summary>
        public bool IsFull()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (_cells[row, col] == CellState.Empty)
                        return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Clears the board
        /// </summary>
        public void Clear()
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    _cells[row, col] = CellState.Empty;
                }
            }
        }

        /// <summary>
        /// Creates a deep copy of the board
        /// </summary>
        public Board Clone()
        {
            var clone = new Board(Size);
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    clone._cells[row, col] = _cells[row, col];
                }
            }
            return clone;
        }

        /// <summary>
        /// Checks for a winner on the board
        /// </summary>
        public GameResult CheckResult()
        {
            // Check rows
            for (int row = 0; row < Size; row++)
            {
                if (_cells[row, 0] != CellState.Empty &&
                    AllEqual(row, 0, 0, 1))
                {
                    return _cells[row, 0] == CellState.X ? GameResult.XWins : GameResult.OWins;
                }
            }

            // Check columns
            for (int col = 0; col < Size; col++)
            {
                if (_cells[0, col] != CellState.Empty &&
                    AllEqual(0, col, 1, 0))
                {
                    return _cells[0, col] == CellState.X ? GameResult.XWins : GameResult.OWins;
                }
            }

            // Check diagonals
            if (_cells[0, 0] != CellState.Empty && AllEqual(0, 0, 1, 1))
            {
                return _cells[0, 0] == CellState.X ? GameResult.XWins : GameResult.OWins;
            }

            if (_cells[0, Size - 1] != CellState.Empty && AllEqual(0, Size - 1, 1, -1))
            {
                return _cells[0, Size - 1] == CellState.X ? GameResult.XWins : GameResult.OWins;
            }

            return IsFull() ? GameResult.Draw : GameResult.InProgress;
        }

        /// <summary>
        /// Returns winning positions if there's a winner
        /// </summary>
        public List<Position>? GetWinningPositions()
        {
            // Check rows
            for (int row = 0; row < Size; row++)
            {
                if (_cells[row, 0] != CellState.Empty && AllEqual(row, 0, 0, 1))
                {
                    return Enumerable.Range(0, Size).Select(c => new Position(row, c)).ToList();
                }
            }

            // Check columns
            for (int col = 0; col < Size; col++)
            {
                if (_cells[0, col] != CellState.Empty && AllEqual(0, col, 1, 0))
                {
                    return Enumerable.Range(0, Size).Select(r => new Position(r, col)).ToList();
                }
            }

            // Check diagonals
            if (_cells[0, 0] != CellState.Empty && AllEqual(0, 0, 1, 1))
            {
                return Enumerable.Range(0, Size).Select(i => new Position(i, i)).ToList();
            }

            if (_cells[0, Size - 1] != CellState.Empty && AllEqual(0, Size - 1, 1, -1))
            {
                return Enumerable.Range(0, Size).Select(i => new Position(i, Size - 1 - i)).ToList();
            }

            return null;
        }

        /// <summary>
        /// Counts total moves made on the board
        /// </summary>
        public int MoveCount()
        {
            int count = 0;
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (_cells[row, col] != CellState.Empty)
                        count++;
                }
            }
            return count;
        }

        private bool AllEqual(int startRow, int startCol, int dRow, int dCol)
        {
            CellState first = _cells[startRow, startCol];
            for (int i = 1; i < Size; i++)
            {
                if (_cells[startRow + i * dRow, startCol + i * dCol] != first)
                    return false;
            }
            return true;
        }

        private void ValidatePosition(int row, int col)
        {
            if (!IsValidPosition(row, col))
            {
                throw new ArgumentOutOfRangeException(
                    $"Position ({row}, {col}) is out of bounds for board size {Size}.");
            }
        }
    }
}
