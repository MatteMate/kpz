namespace TicTacToe.UI
{
    using TicTacToe.Logic;
    using TicTacToe.Patterns.Singleton;
    using TicTacToe.Models;

    /// <summary>
    /// Main menu form - entry point of the application UI
    /// </summary>
    public class MainMenuForm : Form
    {
        private Button _playButton = null!;
        private Button _settingsButton = null!;
        private Button _statsButton = null!;
        private Button _exitButton = null!;
        private Label _titleLabel = null!;
        private Label _subtitleLabel = null!;
        private Panel _buttonPanel = null!;
        private readonly GameController _controller;

        public MainMenuForm(GameController controller)
        {
            _controller = controller;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Tic Tac Toe - Main Menu";
            Size = new Size(500, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            // Title
            _titleLabel = new Label
            {
                Text = "Tic Tac Toe",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Color.FromArgb(66, 133, 244),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100,
                Padding = new Padding(0, 20, 0, 0)
            };

            _subtitleLabel = new Label
            {
                Text = "A classic game with modern design",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            // Button panel
            _buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(100, 30, 100, 30)
            };

            _playButton = CreateMenuButton("Play Game", 0, Color.FromArgb(66, 133, 244));
            _playButton.Click += OnPlayClick;

            _settingsButton = CreateMenuButton("Settings", 60, Color.FromArgb(100, 100, 100));
            _settingsButton.Click += OnSettingsClick;

            _statsButton = CreateMenuButton("Statistics", 120, Color.FromArgb(52, 168, 83));
            _statsButton.Click += OnStatsClick;

            _exitButton = CreateMenuButton("Exit", 180, Color.FromArgb(234, 67, 53));
            _exitButton.Click += (s, e) => Close();

            _buttonPanel.Controls.AddRange(new Control[] { _playButton, _settingsButton, _statsButton, _exitButton });

            // Version label
            var versionLabel = new Label
            {
                Text = "v1.0 | Design Patterns Project",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 30
            };

            Controls.Add(_buttonPanel);
            Controls.Add(_subtitleLabel);
            Controls.Add(_titleLabel);
            Controls.Add(versionLabel);
        }

        private Button CreateMenuButton(string text, int topOffset, Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(280, 48),
                Location = new Point(10, topOffset),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void OnPlayClick(object? sender, EventArgs e)
        {
            var gameForm = new GameForm(_controller);
            Hide();
            gameForm.FormClosed += (s, ev) => Show();
            gameForm.Show();
        }

        private void OnSettingsClick(object? sender, EventArgs e)
        {
            using var form = new SettingsForm();
            form.ShowDialog();
        }

        private void OnStatsClick(object? sender, EventArgs e)
        {
            using var form = new StatsForm(_controller);
            form.ShowDialog();
        }
    }
}
