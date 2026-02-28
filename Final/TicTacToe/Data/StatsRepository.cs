using System.Text.Json;

namespace TicTacToe.Data
{
    using TicTacToe.Models;

    /// <summary>
    /// Interface for data persistence (Dependency Inversion Principle)
    /// </summary>
    public interface IStatsRepository
    {
        void SaveRecord(GameRecord record);
        List<GameRecord> LoadAllRecords();
        GameStatistics GetStatistics(string playerName);
        void ClearAll();
    }

    /// <summary>
    /// JSON file-based statistics repository
    /// Implements data persistence for game records
    /// </summary>
    public class JsonStatsRepository : IStatsRepository
    {
        private readonly string _filePath;
        private List<GameRecord> _records;

        public JsonStatsRepository(string filePath)
        {
            _filePath = filePath;
            _records = LoadFromFile();
        }

        public void SaveRecord(GameRecord record)
        {
            _records.Add(record);
            SaveToFile();
        }

        public List<GameRecord> LoadAllRecords()
        {
            return new List<GameRecord>(_records);
        }

        public GameStatistics GetStatistics(string playerName)
        {
            var stats = new GameStatistics();
            var relevantGames = _records.Where(r =>
                r.Player1Name == playerName || r.Player2Name == playerName).ToList();

            stats.TotalGames = relevantGames.Count;

            foreach (var game in relevantGames)
            {
                bool isPlayer1 = game.Player1Name == playerName;

                if (game.Result == GameResult.Draw)
                {
                    stats.Draws++;
                }
                else if ((game.Result == GameResult.XWins && isPlayer1) ||
                         (game.Result == GameResult.OWins && !isPlayer1))
                {
                    stats.Wins++;
                }
                else
                {
                    stats.Losses++;
                }
            }

            if (relevantGames.Count > 0)
            {
                stats.AverageMovesPerGame = relevantGames.Average(r => r.TotalMoves);
                stats.AverageGameDuration = relevantGames.Average(r => r.DurationSeconds);
            }

            CalculateWinStreaks(stats, relevantGames, playerName);

            return stats;
        }

        public void ClearAll()
        {
            _records.Clear();
            SaveToFile();
        }

        private void CalculateWinStreaks(GameStatistics stats, List<GameRecord> games, string playerName)
        {
            int currentStreak = 0;
            int bestStreak = 0;

            foreach (var game in games.OrderBy(g => g.Date))
            {
                bool isPlayer1 = game.Player1Name == playerName;
                bool won = (game.Result == GameResult.XWins && isPlayer1) ||
                           (game.Result == GameResult.OWins && !isPlayer1);

                if (won)
                {
                    currentStreak++;
                    bestStreak = Math.Max(bestStreak, currentStreak);
                }
                else
                {
                    currentStreak = 0;
                }
            }

            stats.CurrentWinStreak = currentStreak;
            stats.BestWinStreak = bestStreak;
        }

        private List<GameRecord> LoadFromFile()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<GameRecord>>(json) ?? new List<GameRecord>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading stats: {ex.Message}");
            }
            return new List<GameRecord>();
        }

        private void SaveToFile()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_records, options);
                string? directory = Path.GetDirectoryName(_filePath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving stats: {ex.Message}");
            }
        }
    }
}
