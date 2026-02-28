namespace TicTacToe.UI
{
    using TicTacToe.Models;
    using TicTacToe.Logic;
    using TicTacToe.Patterns.Singleton;

    /// <summary>
    /// Statistics form showing game history and player stats
    /// </summary>
    public class StatsForm : Form
    {
        private readonly GameController _controller;
        private TabControl _tabControl = null!;
        private DataGridView _historyGrid = null!;
        private Panel _statsPanel = null!;
        private Button _clearButton = null!;
        private Button _closeButton = null!;

        public StatsForm(GameController controller)
        {
            _controller = controller;
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Text = "Game Statistics";
            Size = new Size(650, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(10, 5)
            };

            // Stats tab
            var statsTab = new TabPage("Player Statistics");
            _statsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };
            statsTab.Controls.Add(_statsPanel);

            // History tab
            var historyTab = new TabPage("Game History");
            _historyGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            _historyGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 254);
            _historyGrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            _historyGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(66, 133, 244);
            _historyGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _historyGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            _historyGrid.EnableHeadersVisualStyles = false;
            historyTab.Controls.Add(_historyGrid);

            _tabControl.TabPages.Add(statsTab);
            _tabControl.TabPages.Add(historyTab);

            // Bottom panel
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(10)
            };

            _clearButton = new Button
            {
                Text = "Clear Statistics",
                Size = new Size(140, 35),
                Location = new Point(10, 8),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9)
            };
            _clearButton.Click += OnClearClick;

            _closeButton = new Button
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(520, 8),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(66, 133, 244),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };

            bottomPanel.Controls.Add(_clearButton);
            bottomPanel.Controls.Add(_closeButton);

            Controls.Add(_tabControl);
            Controls.Add(bottomPanel);

            CancelButton = _closeButton;
        }

        private void LoadData()
        {
            LoadStatistics();
            LoadHistory();
        }

        private void LoadStatistics()
        {
            _statsPanel.Controls.Clear();
            var settings = GameSettings.Instance;
            var stats = _controller.GetStatistics(settings.Player1Name);

            int y = 10;

            // Title
            var titleLabel = new Label
            {
                Text = $"Statistics for {settings.Player1Name}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(66, 133, 244),
                Location = new Point(10, y),
                AutoSize = true
            };
            _statsPanel.Controls.Add(titleLabel);
            y += 50;

            // Stats grid
            AddStatRow("Total Games:", stats.TotalGames.ToString(), ref y);
            AddStatRow("Wins:", stats.Wins.ToString(), ref y, Color.FromArgb(52, 168, 83));
            AddStatRow("Losses:", stats.Losses.ToString(), ref y, Color.FromArgb(234, 67, 53));
            AddStatRow("Draws:", stats.Draws.ToString(), ref y, Color.Gray);
            AddStatRow("Win Rate:", $"{stats.WinRate:F1}%", ref y);
            AddStatRow("Avg Moves/Game:", $"{stats.AverageMovesPerGame:F1}", ref y);
            AddStatRow("Avg Duration:", $"{stats.AverageGameDuration:F1}s", ref y);
            AddStatRow("Current Win Streak:", stats.CurrentWinStreak.ToString(), ref y);
            AddStatRow("Best Win Streak:", stats.BestWinStreak.ToString(), ref y);

            // Win rate bar
            y += 20;
            var barLabel = new Label
            {
                Text = "Win Rate Visualization:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, y),
                AutoSize = true
            };
            _statsPanel.Controls.Add(barLabel);
            y += 30;

            var barPanel = new Panel
            {
                Location = new Point(10, y),
                Size = new Size(400, 30),
                BackColor = Color.FromArgb(234, 67, 53),
                BorderStyle = BorderStyle.FixedSingle
            };

            int winWidth = stats.TotalGames > 0 ? (int)(400.0 * stats.Wins / stats.TotalGames) : 0;
            int drawWidth = stats.TotalGames > 0 ? (int)(400.0 * stats.Draws / stats.TotalGames) : 0;

            var winPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(winWidth, 28),
                BackColor = Color.FromArgb(52, 168, 83)
            };

            var drawPanel = new Panel
            {
                Location = new Point(winWidth, 0),
                Size = new Size(drawWidth, 28),
                BackColor = Color.FromArgb(251, 188, 4)
            };

            barPanel.Controls.Add(winPanel);
            barPanel.Controls.Add(drawPanel);
            _statsPanel.Controls.Add(barPanel);

            y += 40;
            var legendLabel = new Label
            {
                Text = "■ Wins  ■ Draws  ■ Losses",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, y),
                AutoSize = true
            };
            _statsPanel.Controls.Add(legendLabel);
        }

        private void AddStatRow(string label, string value, ref int y, Color? valueColor = null)
        {
            var labelControl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, y),
                Size = new Size(200, 25)
            };

            var valueControl = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = valueColor ?? Color.Black,
                Location = new Point(210, y),
                AutoSize = true
            };

            _statsPanel.Controls.Add(labelControl);
            _statsPanel.Controls.Add(valueControl);
            y += 30;
        }

        private void LoadHistory()
        {
            var records = _controller.GetAllRecords();

            _historyGrid.Columns.Clear();
            _historyGrid.Columns.Add("Date", "Date");
            _historyGrid.Columns.Add("Player1", "Player 1");
            _historyGrid.Columns.Add("Player2", "Player 2");
            _historyGrid.Columns.Add("Result", "Result");
            _historyGrid.Columns.Add("Moves", "Moves");
            _historyGrid.Columns.Add("Duration", "Duration");
            _historyGrid.Columns.Add("Difficulty", "AI Level");

            foreach (var record in records.OrderByDescending(r => r.Date))
            {
                _historyGrid.Rows.Add(
                    record.Date.ToString("yyyy-MM-dd HH:mm"),
                    record.Player1Name,
                    record.Player2Name,
                    record.ResultDescription,
                    record.TotalMoves,
                    $"{record.DurationSeconds:F1}s",
                    record.AiDifficulty.ToString()
                );
            }
        }

        private void OnClearClick(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear all statistics?",
                "Clear Statistics",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                _controller.ClearStatistics();
                LoadData();
                MessageBox.Show("Statistics cleared.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
