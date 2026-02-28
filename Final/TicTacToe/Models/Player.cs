namespace TicTacToe.Models
{
    /// <summary>
    /// Represents a player in the game
    /// </summary>
    public class Player
    {
        public string Name { get; }
        public CellState Mark { get; }
        public PlayerType Type { get; }

        public Player(string name, CellState mark, PlayerType type)
        {
            if (mark == CellState.Empty)
                throw new ArgumentException("Player cannot have an empty mark.");

            Name = name;
            Mark = mark;
            Type = type;
        }

        public override string ToString() => $"{Name} ({Mark})";
    }
}
