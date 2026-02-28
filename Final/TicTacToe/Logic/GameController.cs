namespace TicTacToe.Logic
{
    using TicTacToe.Models;
    using TicTacToe.Patterns.Command;
    using TicTacToe.Patterns.Observer;
    using TicTacToe.Patterns.Strategy;
    using TicTacToe.Patterns.Singleton;
    using TicTacToe.Patterns.Factory;
    using TicTacToe.Data;

    /// <summary>
    /// Main game controller that coordinates all game logic.
    /// Uses Observer pattern to notify UI of changes.
    /// Uses Command pattern for undo/redo.
    /// Uses Strategy pattern for AI.
    /// </summary>
    public class GameController : IGameObservable
    {
        private Board _board;
        private Player _player1;
        private Player _player2;
        private Player _currentPlayer;
        private IAiStrategy? _aiStrategy;
        private readonly CommandHistory _commandHistory;
        private readonly IStatsRepository _statsRepository;
        private DateTime _gameStartTime;
        private bool _isGameOver;

        // Observer pattern events
        public event EventHandler<MoveEventArgs>? MoveMade;
        public event EventHandler<GameOverEventArgs>? GameOver;
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;
        public event EventHandler<UndoEventArgs>? UndoPerformed;
        public event EventHandler? GameStarted;
#pragma warning disable CS0067
        public event EventHandler? GameReset;
#pragma warning restore CS0067

        public Board Board => _board;
        public Player CurrentPlayer => _currentPlayer;
        public Player Player1 => _player1;
        public Player Player2 => _player2;
        public bool IsGameOver => _isGameOver;
        public bool CanUndo => _commandHistory.CanUndo && !_isGameOver;
        public int MoveCount => _commandHistory.UndoCount;
        public List<string> MoveHistory => _commandHistory.GetHistory();

        public GameController(IStatsRepository statsRepository)
        {
            _statsRepository = statsRepository;
            _commandHistory = new CommandHistory();
            _board = new Board();

            var factory = new PlayerFactory();
            _player1 = factory.CreatePlayer("Player 1", CellState.X, PlayerType.Human);
            _player2 = factory.CreatePlayer("Computer", CellState.O, PlayerType.Computer);
            _currentPlayer = _player1;
        }

        /// <summary>
        /// Starts a new game with current settings
        /// </summary>
        public void StartNewGame()
        {
            var settings = GameSettings.Instance;
            var factory = new PlayerFactory();

            _board = new Board(settings.BoardSize);
            _player1 = factory.CreatePlayer(settings.Player1Name, CellState.X, PlayerType.Human);
            _player2 = factory.CreatePlayer(settings.Player2Name, CellState.O, settings.Player2Type);
            _currentPlayer = _player1;
            _isGameOver = false;
            _commandHistory.Clear();
            _gameStartTime = DateTime.Now;

            if (settings.Player2Type == PlayerType.Computer)
            {
                _aiStrategy = AiStrategyFactory.Create(settings.AiDifficulty);
            }
            else
            {
                _aiStrategy = null;
            }

            GameStarted?.Invoke(this, EventArgs.Empty);
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(_currentPlayer));
        }

        /// <summary>
        /// Makes a move at the specified position
        /// </summary>
        public bool MakeMove(int row, int col)
        {
            return MakeMove(new Position(row, col));
        }

        /// <summary>
        /// Makes a move at the specified position
        /// </summary>
        public bool MakeMove(Position position)
        {
            if (_isGameOver)
                return false;

            if (!_board.IsCellEmpty(position))
                return false;

            // Execute move command
            var command = new MakeMoveCommand(_board, position, _currentPlayer.Mark);
            _commandHistory.ExecuteCommand(command);

            // Notify observers
            MoveMade?.Invoke(this, new MoveEventArgs(position, _currentPlayer.Mark, _currentPlayer));

            // Check game result
            var result = _board.CheckResult();
            if (result != GameResult.InProgress)
            {
                EndGame(result);
                return true;
            }

            // Switch turns
            SwitchTurn();
            return true;
        }

        /// <summary>
        /// Gets the AI move for the current computer player
        /// </summary>
        public Position? GetAiMove()
        {
            if (_isGameOver || _aiStrategy == null)
                return null;

            if (_currentPlayer.Type != PlayerType.Computer)
                return null;

            return _aiStrategy.GetMove(_board, _currentPlayer.Mark);
        }

        /// <summary>
        /// Undoes the last move (and AI move if applicable)
        /// </summary>
        public bool UndoMove()
        {
            if (!CanUndo)
                return false;

            // If playing against AI, undo both the AI's move and the player's move
            if (_aiStrategy != null && _commandHistory.UndoCount >= 2)
            {
                var cmd1 = _commandHistory.Undo();
                var cmd2 = _commandHistory.Undo();
                if (cmd1 is MakeMoveCommand move1)
                {
                    UndoPerformed?.Invoke(this, new UndoEventArgs(
                        GetPositionFromCommand(move1)));
                }
                if (cmd2 is MakeMoveCommand move2)
                {
                    UndoPerformed?.Invoke(this, new UndoEventArgs(
                        GetPositionFromCommand(move2)));
                }
                // Current player stays the same (human)
            }
            else
            {
                var cmd = _commandHistory.Undo();
                if (cmd is MakeMoveCommand move)
                {
                    UndoPerformed?.Invoke(this, new UndoEventArgs(
                        GetPositionFromCommand(move)));
                }
                // Switch back to previous player
                _currentPlayer = _currentPlayer == _player1 ? _player2 : _player1;
            }

            _isGameOver = false;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(_currentPlayer));
            return true;
        }

        /// <summary>
        /// Gets statistics for a player
        /// </summary>
        public GameStatistics GetStatistics(string playerName)
        {
            return _statsRepository.GetStatistics(playerName);
        }

        /// <summary>
        /// Gets all game records
        /// </summary>
        public List<GameRecord> GetAllRecords()
        {
            return _statsRepository.LoadAllRecords();
        }

        /// <summary>
        /// Clears all statistics
        /// </summary>
        public void ClearStatistics()
        {
            _statsRepository.ClearAll();
        }

        private void SwitchTurn()
        {
            _currentPlayer = _currentPlayer == _player1 ? _player2 : _player1;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(_currentPlayer));
        }

        private void EndGame(GameResult result)
        {
            _isGameOver = true;
            var winningPositions = _board.GetWinningPositions();

            // Save game record
            var record = new GameRecord
            {
                Date = DateTime.Now,
                Player1Name = _player1.Name,
                Player2Name = _player2.Name,
                Result = result,
                TotalMoves = _board.MoveCount(),
                AiDifficulty = GameSettings.Instance.AiDifficulty,
                DurationSeconds = (DateTime.Now - _gameStartTime).TotalSeconds
            };
            _statsRepository.SaveRecord(record);

            GameOver?.Invoke(this, new GameOverEventArgs(result, winningPositions));
        }

        private static Position GetPositionFromCommand(MakeMoveCommand command)
        {
            // We need to get position from the command description
            var desc = command.Description;
            var parts = desc.Replace("Place ", "").Replace(" at ", "|").Split('|');
            if (parts.Length == 2)
            {
                var posStr = parts[1].Trim('(', ')');
                var coords = posStr.Split(',');
                if (coords.Length == 2 &&
                    int.TryParse(coords[0].Trim(), out int row) &&
                    int.TryParse(coords[1].Trim(), out int col))
                {
                    return new Position(row, col);
                }
            }
            return new Position(0, 0);
        }
    }
}
