namespace TicTacToe.Patterns.Singleton
{
    using TicTacToe.Models;

    /// <summary>
    /// Singleton Pattern: Global game settings
    /// Thread-safe lazy initialization
    /// </summary>
    public sealed class GameSettings
    {
        private static readonly Lazy<GameSettings> _instance =
            new(() => new GameSettings());

        public static GameSettings Instance => _instance.Value;

        // Game configuration
        public string Player1Name { get; set; } = "Player 1";
        public string Player2Name { get; set; } = "Computer";
        public PlayerType Player2Type { get; set; } = PlayerType.Computer;
        public Difficulty AiDifficulty { get; set; } = Difficulty.Medium;
        public int BoardSize { get; set; } = 3;
        public bool SoundEnabled { get; set; } = true;
        public bool AnimationsEnabled { get; set; } = true;

        // Theme settings
        public string ThemeName { get; set; } = "Default";
        public bool DarkMode { get; set; } = false;

        // Stats file path
        public string StatsFilePath { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "game_stats.json");

        private GameSettings()
        {
            // Private constructor for singleton
        }

        /// <summary>
        /// Resets all settings to defaults
        /// </summary>
        public void ResetToDefaults()
        {
            Player1Name = "Player 1";
            Player2Name = "Computer";
            Player2Type = PlayerType.Computer;
            AiDifficulty = Difficulty.Medium;
            BoardSize = 3;
            SoundEnabled = true;
            AnimationsEnabled = true;
            ThemeName = "Default";
            DarkMode = false;
        }

        public override string ToString()
        {
            return $"Settings: {Player1Name} vs {Player2Name} | " +
                   $"Difficulty: {AiDifficulty} | Board: {BoardSize}x{BoardSize} | " +
                   $"Theme: {ThemeName} | Dark: {DarkMode}";
        }
    }
}
