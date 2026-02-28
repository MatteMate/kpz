namespace TicTacToe.Models
{
    /// <summary>
    /// Represents the mark on the board
    /// </summary>
    public enum CellState
    {
        Empty,
        X,
        O
    }

    /// <summary>
    /// Represents the current state of the game
    /// </summary>
    public enum GameResult
    {
        InProgress,
        XWins,
        OWins,
        Draw
    }

    /// <summary>
    /// Represents the game difficulty level
    /// </summary>
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    /// <summary>
    /// Represents the type of player
    /// </summary>
    public enum PlayerType
    {
        Human,
        Computer
    }

    /// <summary>
    /// Represents a position on the board
    /// </summary>
    public struct Position
    {
        public int Row { get; }
        public int Col { get; }

        public Position(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public override string ToString() => $"({Row}, {Col})";

        public override bool Equals(object? obj)
        {
            if (obj is Position other)
                return Row == other.Row && Col == other.Col;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Row, Col);

        public static bool operator ==(Position left, Position right) => left.Equals(right);
        public static bool operator !=(Position left, Position right) => !left.Equals(right);
    }
}
