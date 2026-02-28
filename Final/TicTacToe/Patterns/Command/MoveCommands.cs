namespace TicTacToe.Patterns.Command
{
    using TicTacToe.Models;

    /// <summary>
    /// Command Pattern: Interface for game commands
    /// </summary>
    public interface ICommand
    {
        void Execute();
        void Undo();
        string Description { get; }
    }

    /// <summary>
    /// Command Pattern: Make a move on the board
    /// </summary>
    public class MakeMoveCommand : ICommand
    {
        private readonly Board _board;
        private readonly Position _position;
        private readonly CellState _mark;
        private CellState _previousState;

        public string Description => $"Place {_mark} at {_position}";

        public MakeMoveCommand(Board board, Position position, CellState mark)
        {
            _board = board;
            _position = position;
            _mark = mark;
        }

        public void Execute()
        {
            _previousState = _board.GetCell(_position);
            _board.SetCell(_position, _mark);
        }

        public void Undo()
        {
            _board.SetCell(_position, _previousState);
        }
    }

    /// <summary>
    /// Command Pattern: Manages command history for undo functionality
    /// </summary>
    public class CommandHistory
    {
        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
        public int UndoCount => _undoStack.Count;

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear(); // Clear redo stack on new command
        }

        public ICommand? Undo()
        {
            if (!CanUndo) return null;

            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            return command;
        }

        public ICommand? Redo()
        {
            if (!CanRedo) return null;

            var command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);
            return command;
        }

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public List<string> GetHistory()
        {
            return _undoStack.Reverse().Select(c => c.Description).ToList();
        }
    }
}
