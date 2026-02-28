namespace TicTacToe.Patterns.Observer
{
    using TicTacToe.Models;

    /// <summary>
    /// Observer Pattern: Event arguments for game events
    /// </summary>
    public class GameEventArgs : EventArgs
    {
        public string EventType { get; }
        public object? Data { get; }

        public GameEventArgs(string eventType, object? data = null)
        {
            EventType = eventType;
            Data = data;
        }
    }

    public class MoveEventArgs : GameEventArgs
    {
        public Position Position { get; }
        public CellState Mark { get; }
        public Player Player { get; }

        public MoveEventArgs(Position position, CellState mark, Player player)
            : base("Move", null)
        {
            Position = position;
            Mark = mark;
            Player = player;
        }
    }

    public class GameOverEventArgs : GameEventArgs
    {
        public GameResult Result { get; }
        public List<Position>? WinningPositions { get; }

        public GameOverEventArgs(GameResult result, List<Position>? winningPositions)
            : base("GameOver", null)
        {
            Result = result;
            WinningPositions = winningPositions;
        }
    }

    public class TurnChangedEventArgs : GameEventArgs
    {
        public Player CurrentPlayer { get; }

        public TurnChangedEventArgs(Player currentPlayer)
            : base("TurnChanged", null)
        {
            CurrentPlayer = currentPlayer;
        }
    }

    public class UndoEventArgs : GameEventArgs
    {
        public Position UndonePosition { get; }

        public UndoEventArgs(Position position)
            : base("Undo", null)
        {
            UndonePosition = position;
        }
    }

    /// <summary>
    /// Observer Pattern: Interface for game event subscribers
    /// </summary>
    public interface IGameObserver
    {
        void OnMoveMade(object sender, MoveEventArgs e);
        void OnGameOver(object sender, GameOverEventArgs e);
        void OnTurnChanged(object sender, TurnChangedEventArgs e);
        void OnUndo(object sender, UndoEventArgs e);
    }

    /// <summary>
    /// Observer Pattern: Interface for the observable game
    /// </summary>
    public interface IGameObservable
    {
        event EventHandler<MoveEventArgs>? MoveMade;
        event EventHandler<GameOverEventArgs>? GameOver;
        event EventHandler<TurnChangedEventArgs>? TurnChanged;
        event EventHandler<UndoEventArgs>? UndoPerformed;
    }
}
