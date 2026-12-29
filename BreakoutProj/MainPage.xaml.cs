using System.Text.Json;
using Plugin.Maui.Audio;

namespace BreakoutProj
{
    public partial class MainPage : ContentPage
    {
        private bool _gamePlaying,
            _isGameOver,
            _isGameWin,
            _levelSelected,
            _continueClicked,
            _isSoundEnabled,
            _isPaused,
            _confirmReset,
            _loadFailed;

        private int _blocksLeft;
        private short _points, _timeSpent, _bestScore1, _bestScore2, _bestScore3;
        private byte _strikes, _level = 1, _levelUnlocked;
        private byte BlockColumnAmount { get; }
        private const byte PointerOffset = 100, BlockXOffset = 36, BlockYOffset = 16;

        private IDispatcherTimer GameTimer { get; } // created in MainPage()
        private IDispatcherTimer GameSpent { get; } // For measuring the time in seconds
        private IAudioPlayer? _paddleSound;
        private Paddle Paddle { get; }
        private Ball? Ball { get; set; }
        private List<List<Block>> Blocks { get; }
        private List<Block> BlocksToRemove { get; }

        private Rect StartSceneSize { get; }

        private string? BallColour
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public Color? GameColourPrimary
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public Color? GameColourSecondary
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        // For level buttons
        public Color? GameColourTertiaryActive
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public Color? GameColourTertiaryInactive
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        // JSON file management
        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions { WriteIndented = true };

        // Fallback in case User_settings.json does not exist
        private const string DefaultSettingsFile = "User_settings_default.json";

        private readonly string _fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "User_settings.json");
        private GameData _settings;

        public MainPage()
        {
            InitializeComponent();

            BindingContext = this;

            // Fallbacks
            // _levelUnlocked = 1;
            _bestScore1 = 999;
            _bestScore2 = 999;
            _bestScore3 = 999;

            // Set fallback background and ball colours
            GameColourPrimary ??= new Color(100, 149, 237);
            GameColourSecondary ??= new Color(0, 0, 128);
            GameColourTertiaryActive ??= new Color(72, 61, 139);
            GameColourTertiaryInactive ??= new Color(47, 79, 79);

            //BallColour ??= "ball_r.png";

            _settings = new GameData();
            _ = LoadSettings();

            // Check device format (Mobile or PC) and set screenspace accordingly
            if (DeviceInfo.Current.Idiom == DeviceIdiom.Desktop)
            {
                GameArea.WidthRequest = 792;
                GameArea.HeightRequest = 450;
                // MessageLabel.Text = "You are playing on: PC";

                StartSceneSize = new Rect(0, 100, GameArea.WidthRequest, GameArea.HeightRequest);
                AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);

                BlockColumnAmount = 22;
            }
            else if (DeviceInfo.Current.Idiom == DeviceIdiom.Phone || DeviceInfo.Current.Idiom == DeviceIdiom.Tablet)
            {
                GameArea.WidthRequest = 360;
                GameArea.HeightRequest = 640;
                // MessageLabel.Text = "You are playing on: Mobile";

                StartSceneSize = new Rect(0, 100, GameArea.WidthRequest, GameArea.HeightRequest);
                AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);

                BlockColumnAmount = 10;
            }

            // Make paddle
            Paddle = new Paddle(GameArea.WidthRequest / 2, GameArea.HeightRequest - 64);
            GameArea.Children.Add(Paddle.Visual);
            UpdatePaddleVisual();
            _ = SetupPaddleSound();

            // Make ball
            _ = MakeBall();

            // Setup blocks (blocks will be made on level select)
            Blocks = [[], [], [], []];
            BlocksToRemove = [];

            // Make timer
            GameTimer = Dispatcher.CreateTimer();
            GameTimer.Interval = TimeSpan.FromMilliseconds(20);
            GameTimer.Tick += TimerTick;

            // Make timer 2
            GameSpent = Dispatcher.CreateTimer();
            GameSpent.Interval = TimeSpan.FromSeconds(1);
            GameSpent.Tick += TimerTick2;
        }

        private void LevelButton_Clicked(object sender, TappedEventArgs e)
        {
            if (sender == LevelSelect1)
            {
                GameTitle.Text = "Level 1";
                HighestScore.Text = $"Level 1 Shortest Time: {_bestScore1}";
                _level = 1;
            }
            else if (sender == LevelSelect2)
            {
                GameTitle.Text = "Level 2";
                HighestScore.Text = $"Level 2 Shortest Time: {_bestScore2}";
                _level = 2;
            }
            else if (sender == LevelSelect3)
            {
                GameTitle.Text = "Level 3";
                HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";
                _level = 3;
            }

            LevelSelect1.IsVisible = false;
            LevelSelect2.IsVisible = false;
            LevelSelect3.IsVisible = false;
            Settings.IsVisible = false;
            _levelSelected = true;
            MessageLabel.IsVisible = true;
            LevelTimings.IsVisible = false;

            GameArea.SetBinding(BackgroundColorProperty,
                static (MainPage mainPage) => mainPage.GameColourSecondary);
            Paddle.Visual.IsVisible = true;
            Ball?.BallVisual.IsVisible = true;
            Ball?.BallShadingVisual.IsVisible = true;
            
            ContinueButton.IsVisible = false;
            MainMenuButton.IsVisible = false;
        }

        private void GameArea_Tapped(object sender, TappedEventArgs e)
        {
            // Show the level, then start the game, but only after level is selected/continue is clicked
            if (!_gamePlaying && (_levelSelected || _continueClicked) && !_isPaused)
            {
                GameTitle.Text = $"Level {_level}";
                StartGame();
            }
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            // Check if the ball has reached its bounds
            Ball?.Bounce();
            // Used for debugging, check collision between paddle and ball
            // ScoreLabel.Text = 
            //     Ball.GetBallHitBox().IntersectsWith(Paddle.GetPaddleHitBox()) 
            //     ? "Hitting!" : "Not hitting...";

            // Check if the ball has collided with a block
            foreach (var blockList in Blocks)
            {
                foreach (var block in blockList)
                {
                    if (block.IsColliding() && !BlocksToRemove.Contains(block))
                    {
                        Ball?.BounceNow(block.Y-8 <= Ball.GetYPos());

                        switch (block.BlockType)
                        {
                            case 0:
                            case 1:
                            case 2:
                            case 3:
                            case 4:
                            case 5:
                                GameArea.Remove(block.Visual);
                                if (!BlocksToRemove.Contains(block))
                                {
                                    BlocksToRemove.Add(block);
                                    _points++;
                                }

                                break;
                            case 6:
                                // check right
                                if (blockList.IndexOf(block) + 1 <= (blockList.Count - 1))
                                    if (blockList[blockList.IndexOf(block) + 1].Col == block.Col + 1)
                                    {
                                        GameArea.Remove(blockList[blockList.IndexOf(block) + 1].Visual);
                                        GameArea.Remove(blockList[blockList.IndexOf(block) + 1].Overlay);

                                        if (!BlocksToRemove.Contains(blockList[blockList.IndexOf(block) + 1]))
                                        {
                                            BlocksToRemove.Add(blockList[blockList.IndexOf(block) + 1]);

                                            _points++;
                                        }
                                    }

                                // check left
                                if (blockList.IndexOf(block) - 1 >= 0)
                                    if (blockList[blockList.IndexOf(block) - 1].Col == block.Col - 1)
                                    {
                                        GameArea.Remove(blockList[blockList.IndexOf(block) - 1].Visual);
                                        GameArea.Remove(blockList[blockList.IndexOf(block) - 1].Overlay);

                                        if (!BlocksToRemove.Contains(blockList[blockList.IndexOf(block) - 1]))
                                        {
                                            BlocksToRemove.Add(blockList[blockList.IndexOf(block) - 1]);

                                            _points++;
                                        }
                                    }

                                // check up
                                if (Blocks.IndexOf(blockList) - 1 >= 0)
                                    foreach (var blockAbove in Blocks[Blocks.IndexOf(blockList) - 1])
                                        if (blockAbove.Col == block.Col)
                                        {
                                            GameArea.Remove(blockAbove.Visual);
                                            GameArea.Remove(blockAbove.Overlay);

                                            if (!BlocksToRemove.Contains(blockAbove))
                                            {
                                                BlocksToRemove.Add(blockAbove);

                                                _points++;
                                            }
                                        }

                                GameArea.Remove(block.Visual);
                                GameArea.Remove(block.Overlay);

                                if (!BlocksToRemove.Contains(block))
                                {
                                    BlocksToRemove.Add(block);

                                    _points++;
                                }

                                break;
                            case 7:
                            case 8:
                                block.BlockType = 0;
                                GameArea.Remove(block.Overlay);
                                break;
                        }


                        ScoreLabel.Text = $"Blocks left: {BlockColumnAmount * 4 - _points}";

                        if (_points >= 6)
                        {
                            Ball?.GoFasterHarder();
                        }
                        else
                        {
                            Ball?.GoFaster();
                        }
                    }
                }

                _blocksLeft = Blocks[0].Count + Blocks[1].Count + Blocks[2].Count + Blocks[3].Count;
            }

            // Check each row if there's a block that needs removing
            foreach (var blockToRemove in BlocksToRemove)
            {
                Blocks[0].Remove(blockToRemove);
                Blocks[1].Remove(blockToRemove);
                Blocks[2].Remove(blockToRemove);
                Blocks[3].Remove(blockToRemove);
            }

            BlocksToRemove.Clear();

            if (_blocksLeft == 0 && _gamePlaying)
            {
                _isGameWin = true;
                RestartGame();
            }

            // Move the ball
            Ball?.Slide();
            // Update the ball
            UpdateBallVisual();

            // DEBUG CODE
            //TimeSpent.Text = $"X: {Ball.GetXPos()}, Y: {Ball.GetYPos()}";
            //HighestScore.Text = $"XV: {Ball.GetXVel()}, YV: {Ball.GetYVel()}";
        }

        private void TimerTick2(object? sender, EventArgs e)
        {
            // Time Spent
            _timeSpent++;
            TimeSpent.Text = $"Time: {_timeSpent}";
        }

        private void GameArea_Pointer(object sender, PointerEventArgs e)
        {
            if (_gamePlaying)
            {
                var whereIsPoint = e.GetPosition(GameArea);
                if (whereIsPoint != null)
                    Paddle.Slide(whereIsPoint.Value.X - PointerOffset);
                UpdatePaddleVisual();
            }
        }

        private void StartGame()
        {
            // Setup a bunch of things

            _continueClicked = false;
            _levelSelected = false;

            ContinueButton.IsVisible = false;
            MainMenuButton.IsVisible = false;

            ScoreLabel.IsVisible = true;
            _isGameOver = false;
            RestartGame();
            TimeAndHighScore.IsVisible = true;
            _timeSpent = 0;
            TimeSpent.Text = "Time: 0";
            ScoreLabel.Text = $"Blocks left: {BlockColumnAmount * 4}";
            GameTimer.Start();
            GameSpent.Start();
            StartLabel.IsVisible = false;
            PauseButton.IsVisible = true;
            _gamePlaying = true;

            MakeBlocks(Blocks);

            UpdateBlockVisual();
        }

        private void RestartGame()
        {
            _points = 0;
            _gamePlaying = false;
            PauseButton.IsVisible = false;
            // Stop frame timer and regular timer
            GameTimer.Stop();
            GameSpent.Stop();
            // Reset ball and paddle
            Ball?.SlowDown(false);
            Ball?.RestartBallPos();
            Paddle.RestartPaddlePos();
            UpdatePaddleVisual();
            // Clear blocks
            foreach (var blockList in Blocks)
            {
                foreach (var block in blockList)
                {
                    GameArea.Remove(block.Visual);
                    GameArea.Remove(block.Overlay);
                }

                blockList.Clear();
            }

            // On failure
            if (_isGameOver)
            {
                _strikes = 0;
                GameTitle.Text = "Game Over!";
                ContinueButton.Text = "Retry";
                StartLabel.IsVisible = true;
                switch (_level)
                {
                    case 1:
                        MessageLabel.Text = $"Shortest Time: {_bestScore1}";
                        break;
                    case 2:
                        MessageLabel.Text = $"Shortest Time: {_bestScore2}";
                        break;
                    case 3:
                        MessageLabel.Text = $"Shortest Time: {_bestScore3}";
                        break;
                }

                ContinueButton.IsVisible = true;
                MainMenuButton.IsVisible = true;
            }
            // On success
            else if (_isGameWin)
            {
                _strikes = 0;
                ContinueButton.Text = "Next Level";
                StartLabel.IsVisible = true;

                if (_timeSpent < _bestScore1 && _level == 1)
                {
                    _bestScore1 = _timeSpent;
                }

                if (_timeSpent < _bestScore2 && _level == 2)
                {
                    _bestScore2 = _timeSpent;
                }

                if (_timeSpent < _bestScore3 && _level == 3)
                {
                    _bestScore3 = _timeSpent;
                }

                switch (_level)
                {
                    case 0:
                    case 1:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore1}";
                        if (_levelUnlocked <= 1)
                            _levelUnlocked++;

                        HighestScore.Text = $"Level 2 Shortest Time: {_bestScore2}";
                        break;
                    case 2:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore2}";
                        if (_levelUnlocked == 2)
                            _levelUnlocked++;

                        HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";
                        break;
                    case 3:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore3}";

                        HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";
                        break;
                }

                if (_level < 3)
                {
                    ContinueButton.IsVisible = true;
                }

                MainMenuButton.IsVisible = true;

                if (!_loadFailed)
                    _ = SaveSettings(0);
                UnlockLevels();
            }
        }

        private async Task SetupPaddleSound()
        {
            _paddleSound = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("bonk.mp3"));
        }

        private void UpdatePaddleVisual()
        {
            AbsoluteLayout.SetLayoutBounds(Paddle.Visual, Paddle.Bounds);
        }

        private void UpdateBallVisual()
        {
            if (Ball != null)
            {
                AbsoluteLayout.SetLayoutBounds(Ball.BallVisual, Ball.BallBounds);
                AbsoluteLayout.SetLayoutBounds(Ball.BallShadingVisual, Ball.BallBounds);
            }
        }

        private void UpdateBlockVisual()
        {
            foreach (var blockList in Blocks)
            {
                foreach (var block in blockList)
                {
                    AbsoluteLayout.SetLayoutBounds(block.Visual, block.Bounds);
                    AbsoluteLayout.SetLayoutBounds(block.Overlay, block.Bounds);
                }
            }
        }

        private void MakeBlocks(List<List<Block>> blocksItem)
        {
            if (Ball != null)
                for (byte i = 0; i < 4; i++)
                {
                    for (byte j = 0; j < BlockColumnAmount; j++)
                    {
                        switch (i)
                        {
                            case 0:
                                blocksItem[i].Add(new Block(j * BlockXOffset,
                                    8 + i * BlockYOffset,
                                    "Block0.png",
                                    Ball.GetBallHitBox, i, j));
                                break;
                            case 1:
                                blocksItem[i].Add(new Block(j * BlockXOffset,
                                    8 + i * BlockYOffset,
                                    "Block1.png",
                                    Ball.GetBallHitBox, i, j));
                                break;
                            case 2:
                                blocksItem[i].Add(new Block(j * BlockXOffset,
                                    8 + i * BlockYOffset,
                                    "Block2.png",
                                    Ball.GetBallHitBox, i, j));
                                break;
                            case 3:
                                blocksItem[i].Add(new Block(j * BlockXOffset,
                                    8 + i * BlockYOffset,
                                    "Block3.png",
                                    Ball.GetBallHitBox, i, j));
                                break;
                        }
                    }


                    _blocksLeft = Blocks[0].Count + Blocks[1].Count + Blocks[2].Count + Blocks[3].Count;
                }

            foreach (var blockList in blocksItem)
            {
                foreach (var block in blockList)
                {
                    switch (_level)
                    {
                        case 1:
                            while (block.BlockType >= 7)
                                block.RandomizeBlockType();
                            break;

                        case 3:
                            while (block.BlockType == 6)
                                block.RandomizeBlockType();
                            break;
                    }

                    GameArea.Children.Add(block.Visual);

                    AssignBlockIcon(block, _level);
                }
            }

            UpdateBlockVisual();
        }

        private void AssignBlockIcon(Block block, int level)
        {
            switch (block.BlockType, level)
            {
                case (6, 1):
                case (6, 2):
                    block.Overlay.Source = "explosive_icon.png";
                    GameArea.Children.Add(block.Overlay);
                    break;

                case (7, 2):
                case (7, 3):
                case (8, 2):
                case (8, 3):
                    block.Overlay.Source = "reinforced_icon.png";
                    GameArea.Children.Add(block.Overlay);
                    break;
            }
        }

        private void BallMiss()
        {
            _strikes++;

            if (_strikes >= 3)
            {
                _isGameOver = true;
                RestartGame();
            }

            // Total Blocks Calculated by BlockColumnAmount * 4 / 2, thus can be shortened to BlockColumnAmount*2
            Ball?.SlowDown(_blocksLeft <= BlockColumnAmount * 2);
        }

        private void PlayPaddleBonk()
        {
            if (_isSoundEnabled)
                _paddleSound?.Play();
        }

        private async void Settings_Clicked(object? sender, TappedEventArgs tappedEventArgs)
        {
            try // Rider complains that exceptions unhandled by async void will cause crashes
            {
                if (sender == Settings)
                {
                    Settings.IsVisible = false;
                    LevelSelect1.IsVisible = false;
                    LevelSelect2.IsVisible = false;
                    LevelSelect3.IsVisible = false;
                    MessageLabel.IsVisible = false;
                    LevelTimings.IsVisible = false;

                    SettingsMenu.IsVisible = true;
                }
                else if (sender == Settings1)
                {
                    Settings1.Text = _isSoundEnabled ? "Enable Sound" : "Disable Sound";

                    _isSoundEnabled = !_isSoundEnabled;
                }
                else if (sender == Settings2)
                {
                    if (!_confirmReset)
                    {
                        Settings2.Text = "Are you sure?";
                        _confirmReset = true;
                    }
                    else
                    {
                        _confirmReset = false;
                        File.Delete(Path.Combine(FileSystem.Current.AppDataDirectory, "User_settings.json"));
                        // Loads in default file to reset active data
                        await LoadSettings();

                        if (Settings3.SelectedItem != null)
                            Settings3.SelectedItem = null;
                        if (Settings4.SelectedItem != null)
                            Settings4.SelectedItem = null;
                        if (!_loadFailed)
                            Settings2.Text = "Data Deleted!";
                        else
                        {
                            Settings2.Text = "Error reading Default file!";
                            System.Diagnostics.Debug.WriteLine("The app couldn't read the default settings file " +
                                                               "for some reason, try reinstalling!");
                        }
                    }
                }
                else if (sender == SettingsExit)
                {
                    SettingsMenu.IsVisible = false;
                    Settings.IsVisible = true;
                    LevelSelect1.IsVisible = true;
                    LevelSelect2.IsVisible = true;
                    LevelSelect3.IsVisible = true;
                    LevelTimings.IsVisible = true;
                    if (_confirmReset)
                    {
                        _confirmReset = false;
                    }

                    Settings2.Text = "Reset Data";
                }

                if (!_loadFailed)
                {
                    _ = SaveSettings(1);
                    _ = SaveSettings(2);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void ColourSelected(object sender, EventArgs eventArgs)
        {
            var colourPicker = (Picker)sender;
            var isBallOrGame = sender == Settings3;

            if (Ball != null)
                switch (colourPicker.SelectedIndex, isGameOrBall: isBallOrGame)
                {
                    case (0, true):
                        Ball.BallVisual.Source = "ball_r.png";
                        BallColour = "ball_r.png";
                        break;
                    case (1, true):
                        Ball.BallVisual.Source = "ball_g.png";
                        BallColour = "ball_g.png";
                        break;
                    case (2, true):
                        Ball.BallVisual.Source = "ball_b.png";
                        BallColour = "ball_b.png";
                        break;

                    case (0, false): // Blue
                        GameColourPrimary = Color.FromRgb(100, 149, 237);
                        GameColourSecondary = Color.FromRgb(0, 0, 128);
                        GameColourTertiaryActive = Color.FromRgb(72, 61, 139);
                        GameColourTertiaryInactive = Color.FromRgb(47, 79, 79);
                        break;
                    case (1, false): // Green
                        GameColourPrimary = Color.FromRgb(100, 237, 149);
                        GameColourSecondary = Color.FromRgb(0, 128, 0);
                        GameColourTertiaryActive = Color.FromRgb(72, 139, 61);
                        GameColourTertiaryInactive = Color.FromRgb(79, 79, 47);
                        break;
                    case (2, false): // Red
                        GameColourPrimary = Color.FromRgb(237, 149, 100);
                        GameColourSecondary = Color.FromRgb(128, 0, 0);
                        GameColourTertiaryActive = Color.FromRgb(139, 61, 72);
                        GameColourTertiaryInactive = Color.FromRgb(79, 47, 79);
                        break;
                }

            if (!_loadFailed)
            {
                _ = SaveSettings(1);
                _ = SaveSettings(2);
            }
        }

        private void PauseButton_Clicked(object sender, EventArgs e)
        {
            if (_gamePlaying)
            {
                _isPaused = true;
                GameTimer.Stop();
                GameSpent.Stop();
                PauseButton.Text = "Resume";
                _gamePlaying = false;
            }
            else
            {
                _isPaused = false;
                GameTimer.Start();
                GameSpent.Start();
                PauseButton.Text = "Pause";
                _gamePlaying = true;
            }
        }

        private void ContinueButton_Clicked(object sender, EventArgs e)
        {
            MessageLabel.Text = "Tap/Click to start";

            // Just in case
            if (_level < 3 && _isGameWin)
            {
                _level++;

                _continueClicked = true;
            }
            else if (_isGameOver)
            {
                // Continue without changing the level
                _continueClicked = true;
            }

            switch (_level)
            {
                case 0:
                case 1:
                    GameTitle.Text = "Level 1";
                    HighestScore.Text = $"Level 1 Shortest Time: {_bestScore1}";

                    _isGameWin = false;
                    _isGameOver = false;

                    LevelButton_Clicked(LevelSelect1, (TappedEventArgs)e);
                    break;

                case 2:
                    GameTitle.Text = "Level 2";
                    HighestScore.Text = $"Level 2 Shortest Time: {_bestScore2}";

                    _isGameWin = false;
                    _isGameOver = false;

                    LevelButton_Clicked(LevelSelect2, (TappedEventArgs)e);
                    break;

                case 3:
                    GameTitle.Text = "Level 3";
                    HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";

                    _isGameWin = false;
                    _isGameOver = false;

                    LevelButton_Clicked(LevelSelect3, (TappedEventArgs)e);
                    break;
            }
        }

        private void ExitButton_Clicked(object sender, EventArgs e)
        {
            // Basically just undo LevelButton_Clicked, most other stuff is reset when RestartGame is called
            GameArea.SetBinding(BackgroundColorProperty,
                static (MainPage mainPage) => mainPage.GameColourPrimary);

            Paddle.Visual.IsVisible = false;
            Ball?.BallVisual.IsVisible = false;
            Ball?.BallShadingVisual.IsVisible = false;

            LevelSelect1.IsVisible = true;
            LevelSelect2.IsVisible = true;
            LevelSelect3.IsVisible = true;
            Settings.IsVisible = true;
            _levelSelected = false;
            MessageLabel.IsVisible = false;
            LevelTimings.IsVisible = true;

            ScoreLabel.IsVisible = false;
            TimeAndHighScore.IsVisible = false;

            ContinueButton.IsVisible = false;
            MainMenuButton.IsVisible = false;

            GameTitle.Text = "BreakOut!";

            _isGameWin = false;

            LevelTimings.Text = $"Level 1 Shortest Time: {_bestScore1} seconds\n" +
                                $"Level 2 Shortest Time: {_bestScore2} seconds\n" +
                                $"Level 3 Shortest Time: {_bestScore3} seconds";

            MessageLabel.Text = "Tap/Click to start";
        }

        private void UnlockLevels()
        {
            // Fix levels not saving properly
            switch (_levelUnlocked)
            {
                case 1:
                    LevelSelect2.SetBinding(BackgroundColorProperty,
                        static (MainPage mainPage) => mainPage.GameColourTertiaryInactive);
                    LevelSelect2.IsEnabled = false;
                    LevelSelect3.SetBinding(BackgroundColorProperty,
                        static (MainPage mainPage) => mainPage.GameColourTertiaryInactive);
                    LevelSelect3.IsEnabled = false;
                    break;

                case 2:
                    LevelSelect2.SetBinding(BackgroundColorProperty,
                        static (MainPage mainPage) => mainPage.GameColourTertiaryActive);
                    LevelSelect2.IsEnabled = true;
                    break;

                case 3:
                    LevelSelect2.SetBinding(BackgroundColorProperty,
                        static (MainPage mainPage) => mainPage.GameColourTertiaryActive);
                    LevelSelect2.IsEnabled = true;
                    LevelSelect3.SetBinding(BackgroundColorProperty,
                        static (MainPage mainPage) => mainPage.GameColourTertiaryActive);
                    LevelSelect3.IsEnabled = true;
                    break;
            }
        }

        private async Task MakeBall()
        {
            while (!_settings.IsFileLoaded)
            {
                await Task.Delay(100);
            }

            Ball = new Ball(GameArea.WidthRequest / 2,
                GameArea.HeightRequest / 2,
                GameArea.WidthRequest,
                GameArea.HeightRequest,
                Paddle.GetPaddleHitBoxLeft,
                Paddle.GetPaddleHitBoxMiddle,
                Paddle.GetPaddleHitBoxRight,
                BallMiss,
                PlayPaddleBonk,
                BallColour
            );
            GameArea.Children.Add(Ball.BallVisual);
            GameArea.Children.Add(Ball.BallShadingVisual);
            UpdateBallVisual();

            if (!_loadFailed)
            {
                GameArea.IsEnabled = true;
                GameArea.IsVisible = true;
            }
        }

        private async Task LoadSettings()
        {
            _loadFailed = false;

            if (File.Exists(_fileName))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(_fileName);
                    var loadedData = JsonSerializer.Deserialize<GameData>(json);
                    if (loadedData != null)
                    {
                        _settings = loadedData;
                    }

                    _settings.IsFileLoaded = true;
                    // For debugging a scenario where _fileName doesn't load
                    //throw new Exception();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                    _loadFailed = true;
                }
            }
            else
            {
                try
                {
                    await using var unreadJson = await FileSystem.OpenAppPackageFileAsync(DefaultSettingsFile);
                    using var reader = new StreamReader(unreadJson);
                    var json = await reader.ReadToEndAsync();
                    var loadedData = JsonSerializer.Deserialize<GameData>(json);
                    if (loadedData != null)
                    {
                        _settings = loadedData;
                    }

                    unreadJson.Close();

                    _settings.IsFileLoaded = true;
                    // For debugging a scenario where DefaultSettingsFile doesn't load
                    //throw new Exception();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                    _loadFailed = true;
                }
            }

            _bestScore1 = _settings.HighScore1;
            _bestScore2 = _settings.HighScore2;
            _bestScore3 = _settings.HighScore3;

            _levelUnlocked = _settings.LevelUnlocked;
            _isSoundEnabled = _settings.IsSoundEnabled;
            Settings1.Text = _isSoundEnabled ? "Disable Sound" : "Enable Sound";

            HighestScore.Text = $"Level 1 Shortest Time: {_bestScore1} seconds";

            LevelTimings.Text = $"Level 1 Shortest Time: {_bestScore1} seconds\n" +
                                $"Level 2 Shortest Time: {_bestScore2} seconds\n" +
                                $"Level 3 Shortest Time: {_bestScore3} seconds";

            BallColour = _settings.BallColour;
            Ball?.BallVisual.Source = BallColour;

            if (_settings.GameColourPrimaryValues != null)
                GameColourPrimary = Color.FromRgb(_settings.GameColourPrimaryValues[0],
                    _settings.GameColourPrimaryValues[1], _settings.GameColourPrimaryValues[2]);

            if (_settings.GameColourSecondaryValues != null)
                GameColourSecondary = Color.FromRgb(_settings.GameColourSecondaryValues[0],
                    _settings.GameColourSecondaryValues[1], _settings.GameColourSecondaryValues[2]);

            if (_settings.GameColourTertiaryActiveValues != null)
                GameColourTertiaryActive = Color.FromRgb(_settings.GameColourTertiaryActiveValues[0],
                    _settings.GameColourTertiaryActiveValues[1], _settings.GameColourTertiaryActiveValues[2]);

            if (_settings.GameColourTertiaryInactiveValues != null)
                GameColourTertiaryInactive = Color.FromRgb(_settings.GameColourTertiaryInactiveValues[0],
                    _settings.GameColourTertiaryInactiveValues[1], _settings.GameColourTertiaryInactiveValues[2]);

            UnlockLevels();

            // Used as User_settings.json is reset on second load
            if (!_loadFailed)
            {
                await SaveSettings(0);
                await SaveSettings(1);
                await SaveSettings(2);
            }
            else
            {
                GameArea.IsVisible = false;
                GameArea.IsEnabled = false;
                EmergencyLabel.IsVisible = true;
            }

            if (!_settings.IsFileLoaded)
                _settings.IsFileLoaded = true;
        }

        // whatToSave is scores & levels(0), most settings(1), and ballColour(2)
        private async Task SaveSettings(byte whatToSave)
        {
            switch (whatToSave)
            {
                case 0:
                    _settings.HighScore1 = _bestScore1;
                    _settings.HighScore2 = _bestScore2;
                    _settings.HighScore3 = _bestScore3;
                    _settings.LevelUnlocked = _levelUnlocked;
                    break;

                case 1:
                    _settings.IsSoundEnabled = _isSoundEnabled;

                    if (GameColourPrimary != null)
                    {
                        GameColourPrimary.ToRgb(out var primaryRed, out var primaryGreen, out var primaryBlue);

                        _settings.GameColourPrimaryValues =
                            [primaryRed, primaryGreen, primaryBlue];
                    }

                    if (GameColourSecondary != null)
                    {
                        GameColourSecondary.ToRgb(out var secondaryRed, out var secondaryGreen, out var secondaryBlue);

                        _settings.GameColourSecondaryValues =
                            [secondaryRed, secondaryGreen, secondaryBlue];
                    }

                    if (GameColourTertiaryActive != null)
                    {
                        GameColourTertiaryActive.ToRgb(out var tertiaryActiveRed, out var tertiaryActiveGreen,
                            out var tertiaryActiveBlue);

                        _settings.GameColourTertiaryActiveValues =
                            [tertiaryActiveRed, tertiaryActiveGreen, tertiaryActiveBlue];
                    }

                    if (GameColourTertiaryInactive != null)
                    {
                        GameColourTertiaryInactive.ToRgb(out var tertiaryInactiveRed, out var tertiaryInactiveGreen,
                            out var tertiaryInactiveBlue);

                        _settings.GameColourTertiaryInactiveValues =
                            [tertiaryInactiveRed, tertiaryInactiveGreen, tertiaryInactiveBlue];
                    }

                    break;

                case 2:
                    if (BallColour != null)
                        _settings.BallColour = BallColour;
                    break;
            }

            try
            {
                var json = JsonSerializer.Serialize(_settings, JsonOptions);
                await File.WriteAllTextAsync(_fileName, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }
}