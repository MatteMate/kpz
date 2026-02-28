namespace TicTacToe.Models
{
    /// <summary>
    /// Represents a single game record for statistics
    /// </summary>
    public class GameRecord
    {
        public DateTime Date { get; set; }
        public string Player1Name { get; set; } = "";
        public string Player2Name { get; set; } = "";
        public GameResult Result { get; set; }
        public int TotalMoves { get; set; }
        public Difficulty AiDifficulty { get; set; }
        public double DurationSeconds { get; set; }

        public string ResultDescription => Result switch
        {
            GameResult.XWins => $"{Player1Name} wins!",
            GameResult.OWins => $"{Player2Name} wins!",
            GameResult.Draw => "Draw",
            _ => "In progress"
        };
    }

    /// <summary>
    /// Aggregated statistics
    /// </summary>
    public class GameStatistics
    {
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public double WinRate => TotalGames > 0 ? (double)Wins / TotalGames * 100 : 0;
        public double AverageMovesPerGame { get; set; }
        public double AverageGameDuration { get; set; }
        public int CurrentWinStreak { get; set; }
        public int BestWinStreak { get; set; }
    }
}
