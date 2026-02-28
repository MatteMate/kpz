namespace TicTacToe.UI
{
    using TicTacToe.Models;
    using TicTacToe.Logic;
    using TicTacToe.Patterns.Singleton;
    using TicTacToe.Patterns.Observer;

    /// <summary>
    /// Main game form with board UI
    /// </summary>
    public class GameForm : Form
    {
        private readonly GameController _controller;
        private Button[,] _boardButtons = null!;
        private Label _statusLabel = null!;
        private Label _turnLabel = null!;
        private Button _newGameButton = null!;
        private Button _undoButton = null!;
        private Button _settingsButton = null!;
        private Button _statsButton = null!;
        private Panel _boardPanel = null!;
        private Panel _controlPanel = null!;
        private Panel _infoPanel = null!;
        private ListBox _historyList = null!;
        private Label _historyLabel = null!;
        private System.Windows.Forms.Timer _aiTimer = null!;
        private readonly Color _xColor = Color.FromArgb(66, 133, 244);
        private readonly Color _oColor = Color.FromArgb(234, 67, 53);
        private readonly Color _winColor = Color.FromArgb(52, 168, 83);
        private readonly Color _boardColor = Color.FromArgb(245, 245, 245);
        private readonly Color _hoverColor = Color.FromArgb(232, 240, 254);

        public GameForm(GameController controller)
        {
            _controller = controller;
            InitializeComponents();
            SubscribeToEvents();
            _controller.StartNewGame();
        }

        private void InitializeComponents()
        {
            // Form settings
            Text = "Tic Tac Toe";
            Size = new Size(800, 650);
            MinimumSize = new Size(700, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Main layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            // Left panel (board)
            var leftPanel = new Panel { Dock = DockStyle.Fill };

            _turnLabel = new Label
            {
                Text = "Player 1's turn (X)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = _xColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(0, 5, 0, 5)
            };

            _boardPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            _statusLabel = new Label
            {
                Text = "Make your move!",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 35
            };

            leftPanel.Controls.Add(_boardPanel);
            leftPanel.Controls.Add(_statusLabel);
            leftPanel.Controls.Add(_turnLabel);

            // Right panel (controls + history)
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 0, 0)
            };

            _controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 220
            };

            _newGameButton = CreateControlButton("New Game", 0);
            _newGameButton.BackColor = Color.FromArgb(66, 133, 244);
            _newGameButton.ForeColor = Color.White;
            _newGameButton.Click += (s, e) => _controller.StartNewGame();

            _undoButton = CreateControlButton("Undo Move", 50);
            _undoButton.BackColor = Color.FromArgb(251, 188, 4);
            _undoButton.ForeColor = Color.White;
            _undoButton.Click += OnUndoClick;

            _settingsButton = CreateControlButton("Settings", 100);
            _settingsButton.BackColor = Color.FromArgb(100, 100, 100);
            _settingsButton.ForeColor = Color.White;
            _settingsButton.Click += OnSettingsClick;

            _statsButton = CreateControlButton("Statistics", 150);
            _statsButton.BackColor = Color.FromArgb(52, 168, 83);
            _statsButton.ForeColor = Color.White;
            _statsButton.Click += OnStatsClick;

            _controlPanel.Controls.AddRange(new Control[] { _newGameButton, _undoButton, _settingsButton, _statsButton });

            _historyLabel = new Label
            {
                Text = "Move History:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };

            _historyList = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            // Info panel at bottom-right
            _infoPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30
            };

            var infoLabel = new Label
            {
                Text = "Tic Tac Toe v1.0",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.LightGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomRight
            };
            _infoPanel.Controls.Add(infoLabel);

            rightPanel.Controls.Add(_historyList);
            rightPanel.Controls.Add(_historyLabel);
            rightPanel.Controls.Add(_controlPanel);
            rightPanel.Controls.Add(_infoPanel);

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);

            Controls.Add(mainLayout);

            // AI timer
            _aiTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _aiTimer.Tick += OnAiTimerTick;

            CreateBoardButtons();
        }

        private Button CreateControlButton(string text, int topOffset)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(240, 40),
                Location = new Point(0, topOffset),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void CreateBoardButtons()
        {
            _boardPanel.Controls.Clear();
            int size = _controller.Board.Size;
            _boardButtons = new Button[size, size];

            int panelSize = Math.Min(_boardPanel.Width, _boardPanel.Height) - 20;
            if (panelSize <= 0) panelSize = 400;
            int cellSize = panelSize / size;
            int startX = (_boardPanel.Width - cellSize * size) / 2;
            int startY = (_boardPanel.Height - cellSize * size) / 2;

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    var btn = new Button
                    {
                        Size = new Size(cellSize, cellSize),
                        Location = new Point(startX + col * cellSize, startY + row * cellSize),
                        Font = new Font("Segoe UI", cellSize / 2, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = _boardColor,
                        Tag = new Position(row, col),
                        Cursor = Cursors.Hand,
                        TabStop = false
                    };
                    btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Click += OnCellClick;
                    btn.MouseEnter += OnCellMouseEnter;
                    btn.MouseLeave += OnCellMouseLeave;

                    _boardButtons[row, col] = btn;
                    _boardPanel.Controls.Add(btn);
                }
            }
        }

        private void SubscribeToEvents()
        {
            _controller.MoveMade += OnMoveMade;
            _controller.GameOver += OnGameOver;
            _controller.TurnChanged += OnTurnChanged;
            _controller.UndoPerformed += OnUndoPerformed;
            _controller.GameStarted += OnGameStarted;
        }

        private void OnCellClick(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Position pos)
            {
                if (_controller.CurrentPlayer.Type == PlayerType.Human)
                {
                    _controller.MakeMove(pos);
                }
            }
        }

        private void OnCellMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Text == "" && !_controller.IsGameOver)
            {
                btn.BackColor = _hoverColor;
            }
        }

        private void OnCellMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Text == "")
            {
                btn.BackColor = _boardColor;
            }
        }

        private void OnMoveMade(object? sender, MoveEventArgs e)
        {
            var btn = _boardButtons[e.Position.Row, e.Position.Col];
            btn.Text = e.Mark == CellState.X ? "X" : "O";
            btn.ForeColor = e.Mark == CellState.X ? _xColor : _oColor;
            btn.BackColor = _boardColor;

            UpdateHistory();
        }

        private void OnGameOver(object? sender, GameOverEventArgs e)
        {
            _aiTimer.Stop();

            string message = e.Result switch
            {
                GameResult.XWins => $"{_controller.Player1.Name} wins!",
                GameResult.OWins => $"{_controller.Player2.Name} wins!",
                GameResult.Draw => "It's a draw!",
                _ => ""
            };

            _statusLabel.Text = message;
            _statusLabel.ForeColor = e.Result == GameResult.Draw ? Color.Gray : _winColor;
            _turnLabel.Text = "Game Over!";
            _turnLabel.ForeColor = Color.DarkGray;

            // Highlight winning cells
            if (e.WinningPositions != null)
            {
                foreach (var pos in e.WinningPositions)
                {
                    _boardButtons[pos.Row, pos.Col].BackColor = Color.FromArgb(200, 230, 201);
                }
            }

            // Disable all board buttons
            DisableBoardButtons();
        }

        private void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            _turnLabel.Text = $"{e.CurrentPlayer.Name}'s turn ({e.CurrentPlayer.Mark})";
            _turnLabel.ForeColor = e.CurrentPlayer.Mark == CellState.X ? _xColor : _oColor;
            _statusLabel.Text = e.CurrentPlayer.Type == PlayerType.Computer ? "Computer is thinking..." : "Make your move!";
            _statusLabel.ForeColor = Color.Gray;
            _undoButton.Enabled = _controller.CanUndo;

            // If it's AI's turn, start timer
            if (e.CurrentPlayer.Type == PlayerType.Computer && !_controller.IsGameOver)
            {
                DisableBoardButtons();
                _aiTimer.Start();
            }
            else
            {
                EnableBoardButtons();
            }
        }

        private void OnUndoPerformed(object? sender, UndoEventArgs e)
        {
            var btn = _boardButtons[e.UndonePosition.Row, e.UndonePosition.Col];
            btn.Text = "";
            btn.BackColor = _boardColor;
            UpdateHistory();
        }

        private void OnGameStarted(object? sender, EventArgs e)
        {
            CreateBoardButtons();
            _statusLabel.Text = "Make your move!";
            _statusLabel.ForeColor = Color.Gray;
            _historyList.Items.Clear();
            _undoButton.Enabled = false;
        }

        private void OnAiTimerTick(object? sender, EventArgs e)
        {
            _aiTimer.Stop();
            var move = _controller.GetAiMove();
            if (move.HasValue)
            {
                _controller.MakeMove(move.Value);
            }
        }

        private void OnUndoClick(object? sender, EventArgs e)
        {
            _controller.UndoMove();
        }

        private void OnSettingsClick(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm();
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                _controller.StartNewGame();
            }
        }

        private void OnStatsClick(object? sender, EventArgs e)
        {
            using var statsForm = new StatsForm(_controller);
            statsForm.ShowDialog();
        }

        private void UpdateHistory()
        {
            _historyList.Items.Clear();
            int i = 1;
            foreach (var move in _controller.MoveHistory)
            {
                _historyList.Items.Add($"{i++}. {move}");
            }
        }

        private void DisableBoardButtons()
        {
            int size = _controller.Board.Size;
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    _boardButtons[r, c].Enabled = false;
                }
            }
        }

        private void EnableBoardButtons()
        {
            int size = _controller.Board.Size;
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    _boardButtons[r, c].Enabled = true;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _aiTimer.Stop();
            _aiTimer.Dispose();
            base.OnFormClosing(e);
        }
    }
}
