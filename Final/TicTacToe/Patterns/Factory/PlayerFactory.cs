namespace TicTacToe.Patterns.Factory
{
    using TicTacToe.Models;
    using TicTacToe.Patterns.Strategy;

    /// <summary>
    /// Factory Pattern: Creates players based on configuration
    /// </summary>
    public interface IPlayerFactory
    {
        Player CreatePlayer(string name, CellState mark, PlayerType type);
    }

    /// <summary>
    /// Factory Pattern: Default player factory
    /// </summary>
    public class PlayerFactory : IPlayerFactory
    {
        public Player CreatePlayer(string name, CellState mark, PlayerType type)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                name = type == PlayerType.Human ? $"Player {mark}" : $"Computer ({mark})";
            }

            return new Player(name, mark, type);
        }
    }

    /// <summary>
    /// Factory Pattern: Creates AI strategies based on difficulty
    /// </summary>
    public static class AiStrategyFactory
    {
        public static IAiStrategy Create(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => new EasyAiStrategy(),
                Difficulty.Medium => new MediumAiStrategy(),
                Difficulty.Hard => new HardAiStrategy(),
                _ => throw new ArgumentException($"Unknown difficulty: {difficulty}")
            };
        }
    }
}
