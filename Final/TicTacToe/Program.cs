using TicTacToe.Data;
using TicTacToe.Logic;
using TicTacToe.Patterns.Singleton;
using TicTacToe.UI;

namespace TicTacToe;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Initialize data repository
        var statsRepo = new JsonStatsRepository(GameSettings.Instance.StatsFilePath);

        // Initialize game controller
        var controller = new GameController(statsRepo);

        // Run main menu
        Application.Run(new MainMenuForm(controller));
    }
}