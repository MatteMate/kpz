namespace TicTacToe.UI
{
    using TicTacToe.Models;
    using TicTacToe.Patterns.Singleton;

    /// <summary>
    /// Settings form for game configuration
    /// </summary>
    public class SettingsForm : Form
    {
        private TextBox _player1NameBox = null!;
        private TextBox _player2NameBox = null!;
        private ComboBox _player2TypeBox = null!;
        private ComboBox _difficultyBox = null!;
        private ComboBox _boardSizeBox = null!;
        private CheckBox _soundCheck = null!;
        private CheckBox _animCheck = null!;
        private CheckBox _darkModeCheck = null!;
        private Button _saveButton = null!;
        private Button _cancelButton = null!;
        private Button _resetButton = null!;

        public SettingsForm()
        {
            InitializeComponents();
            LoadSettings();
        }

        private void InitializeComponents()
        {
            Text = "Settings";
            Size = new Size(450, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            int y = 20;
            int controlWidth = 240;
            int controlX = 170;

            // Title
            var titleLabel = new Label
            {
                Text = "Game Settings",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(66, 133, 244),
                Location = new Point(20, y),
                AutoSize = true
            };
            Controls.Add(titleLabel);
            y += 50;

            // Player 1 name
            AddLabel("Player 1 Name:", 20, y);
            _player1NameBox = new TextBox
            {
                Location = new Point(controlX, y - 2),
                Size = new Size(controlWidth, 28)
            };
            Controls.Add(_player1NameBox);
            y += 40;

            // Player 2 name
            AddLabel("Player 2 Name:", 20, y);
            _player2NameBox = new TextBox
            {
                Location = new Point(controlX, y - 2),
                Size = new Size(controlWidth, 28)
            };
            Controls.Add(_player2NameBox);
            y += 40;

            // Player 2 type
            AddLabel("Player 2 Type:", 20, y);
            _player2TypeBox = new ComboBox
            {
                Location = new Point(controlX, y - 2),
                Size = new Size(controlWidth, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _player2TypeBox.Items.AddRange(new object[] { "Human", "Computer" });
            _player2TypeBox.SelectedIndexChanged += OnPlayer2TypeChanged;
            Controls.Add(_player2TypeBox);
            y += 40;

            // Difficulty
            AddLabel("AI Difficulty:", 20, y);
            _difficultyBox = new ComboBox
            {
                Location = new Point(controlX, y - 2),
                Size = new Size(controlWidth, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _difficultyBox.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            Controls.Add(_difficultyBox);
            y += 40;

            // Board size
            AddLabel("Board Size:", 20, y);
            _boardSizeBox = new ComboBox
            {
                Location = new Point(controlX, y - 2),
                Size = new Size(controlWidth, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _boardSizeBox.Items.AddRange(new object[] { "3x3", "4x4", "5x5" });
            Controls.Add(_boardSizeBox);
            y += 45;

            // Sound
            _soundCheck = new CheckBox
            {
                Text = "Enable Sound",
                Location = new Point(20, y),
                AutoSize = true
            };
            Controls.Add(_soundCheck);
            y += 30;

            // Animations
            _animCheck = new CheckBox
            {
                Text = "Enable Animations",
                Location = new Point(20, y),
                AutoSize = true
            };
            Controls.Add(_animCheck);
            y += 30;

            // Dark mode
            _darkModeCheck = new CheckBox
            {
                Text = "Dark Mode",
                Location = new Point(20, y),
                AutoSize = true
            };
            Controls.Add(_darkModeCheck);
            y += 45;

            // Buttons
            _saveButton = new Button
            {
                Text = "Save",
                Size = new Size(110, 38),
                Location = new Point(20, y),
                BackColor = Color.FromArgb(66, 133, 244),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            _saveButton.Click += OnSaveClick;
            Controls.Add(_saveButton);

            _cancelButton = new Button
            {
                Text = "Cancel",
                Size = new Size(110, 38),
                Location = new Point(140, y),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(_cancelButton);

            _resetButton = new Button
            {
                Text = "Reset Defaults",
                Size = new Size(130, 38),
                Location = new Point(260, y),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 10)
            };
            _resetButton.Click += OnResetClick;
            Controls.Add(_resetButton);

            AcceptButton = _saveButton;
            CancelButton = _cancelButton;
        }

        private Label AddLabel(string text, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            Controls.Add(label);
            return label;
        }

        private void LoadSettings()
        {
            var settings = GameSettings.Instance;
            _player1NameBox.Text = settings.Player1Name;
            _player2NameBox.Text = settings.Player2Name;
            _player2TypeBox.SelectedIndex = settings.Player2Type == PlayerType.Human ? 0 : 1;
            _difficultyBox.SelectedIndex = (int)settings.AiDifficulty;
            _boardSizeBox.SelectedIndex = settings.BoardSize - 3;
            _soundCheck.Checked = settings.SoundEnabled;
            _animCheck.Checked = settings.AnimationsEnabled;
            _darkModeCheck.Checked = settings.DarkMode;

            UpdateDifficultyEnabled();
        }

        private void OnPlayer2TypeChanged(object? sender, EventArgs e)
        {
            UpdateDifficultyEnabled();
        }

        private void UpdateDifficultyEnabled()
        {
            _difficultyBox.Enabled = _player2TypeBox.SelectedIndex == 1;
        }

        private void OnSaveClick(object? sender, EventArgs e)
        {
            var settings = GameSettings.Instance;
            settings.Player1Name = string.IsNullOrWhiteSpace(_player1NameBox.Text) ? "Player 1" : _player1NameBox.Text;
            settings.Player2Name = string.IsNullOrWhiteSpace(_player2NameBox.Text) ? "Player 2" : _player2NameBox.Text;
            settings.Player2Type = _player2TypeBox.SelectedIndex == 0 ? PlayerType.Human : PlayerType.Computer;
            settings.AiDifficulty = (Difficulty)_difficultyBox.SelectedIndex;
            settings.BoardSize = _boardSizeBox.SelectedIndex + 3;
            settings.SoundEnabled = _soundCheck.Checked;
            settings.AnimationsEnabled = _animCheck.Checked;
            settings.DarkMode = _darkModeCheck.Checked;
        }

        private void OnResetClick(object? sender, EventArgs e)
        {
            GameSettings.Instance.ResetToDefaults();
            LoadSettings();
        }
    }
}
