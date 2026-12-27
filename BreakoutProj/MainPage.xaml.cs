using System.Text.Json;
using Plugin.Maui.Audio;

namespace BreakoutProj
{

    public partial class MainPage : ContentPage
    {
        private bool _gamePlaying, _isGameOver, _isGameWin, _levelSelected, _isSoundEnabled, _isPaused, _confirmReset;

        private int _points, _timeSpent, _bestScore1, _bestScore2, _bestScore3, blocksLeft;
        private byte _strikes, _level = 1, _levelUnlocked;
        private byte BlockColumnAmount { get; }
        private const byte PointerOffset = 100, BlockXOffset = 36, BlockYOffset = 16;

        private IDispatcherTimer GameTimer { get; } // created in MainPage()
        private IDispatcherTimer GameSpent { get; } // For measuring the time in seconds
        private IAudioPlayer? _paddleSound;
        private Paddle Paddle { get; }
        private Ball Ball { get; }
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
            new JsonSerializerOptions {  WriteIndented = true };
        
        // Fallback in case User_settings.json does not exist
        private static readonly string DefaultSettingsFile = Path.Combine("User_settings_default.json");
        
        private readonly string _fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "User_settings.json");
        private GameData _settings;

        public MainPage()
        {
            InitializeComponent();
            
            BindingContext = this;

            // Fallbacks
            _levelUnlocked = 1;
            _bestScore1 = 999;
            _bestScore2 = 999;
            _bestScore3 = 999;

            _settings = new GameData();
            _ = LoadSettings();

            // Check device format (Mobile or PC) and set screenspace accordingly
            if (DeviceTypeFinder.FindDeviceFormat() == 0)
            {
                GameArea.WidthRequest = 790;
                GameArea.HeightRequest = 450;
                // MessageLabel.Text = "You are playing on: PC";

                StartSceneSize = new Rect(0, 100, GameArea.WidthRequest, GameArea.HeightRequest);
                AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);

                BlockColumnAmount = 22;
            }
            else if (DeviceTypeFinder.FindDeviceFormat() == 1)
            {
                GameArea.WidthRequest = 360;
                GameArea.HeightRequest = 640;
                // MessageLabel.Text = "You are playing on: Mobile";

                StartSceneSize = new Rect(0, 100, GameArea.WidthRequest, GameArea.HeightRequest);
                AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);

                BlockColumnAmount = 10;
            }
            
            // Set fallback background and ball colours
            GameColourPrimary ??= new Color(100, 149, 237);
            GameColourSecondary ??= new Color(0, 0, 128);
            GameColourTertiaryActive ??= new Color(72, 61, 139);
            GameColourTertiaryInactive ??= new Color(47, 79, 79);

            BallColour ??= "ball_r.png";

            // Make paddle
            Paddle = new Paddle(160, GameArea.HeightRequest - 64);
            GameArea.Children.Add(Paddle.Visual);
            UpdatePaddleVisual();
            _ = SetupPaddleSound();

            // Make ball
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

            UnlockLevels();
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

            // MakeBlocks(Blocks);
        }

        private void GameArea_Tapped(object sender, TappedEventArgs e)
        {
            // Show the level, then start the game
            if (!_gamePlaying && _levelSelected && !_isPaused)
            {
                switch (_level)
                {
                    case 1:
                        GameTitle.Text = "Level 1";
                        break;

                    case 2:
                        GameTitle.Text = "Level 2";
                        break;

                    case 3:
                        GameTitle.Text = "Level 3";
                        break;
                }
                StartGame();
            }
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            // Check if the ball has reached its bounds
            Ball.Bounce();
            // Used for debugging, check collision between paddle and ball
            // ScoreLabel.Text = 
            //     Ball.GetBallHitBox().IntersectsWith(Paddle.GetPaddleHitBox()) 
            //     ? "Hitting!" : "Not hitting...";

            // Check if the ball has collided with a block
            foreach (var blockList in Blocks)
            {
                foreach (var block in blockList)
                {
                    if (block.IsColliding())
                    {
                        Ball.BounceNow();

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
                                if(blockList.IndexOf(block) + 1 <= (blockList.Count-1))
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

                                //if (Blocks.IndexOf(block) + 1 < Blocks.Count)
                                //{
                                //    if (Blocks[Blocks.IndexOf(block) + 1].Col == block.Col + 1 &&
                                //       Blocks[Blocks.IndexOf(block)].Row == block.Row)
                                //    {
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) + 1].Visual);
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) + 1].Overlay);

                                //        if (!BlocksToRemove.Contains(Blocks[Blocks.IndexOf(block) + 1]))
                                //        {
                                //            BlocksToRemove.Add(Blocks[Blocks.IndexOf(block) + 1]);

                                //            _points++;
                                //        }
                                //    }
                                //}

                                // check left
                                if(blockList.IndexOf(block) - 1 >= 0)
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

                                //if (Blocks.IndexOf(block) - 1 >= 0)
                                //{
                                //    if (Blocks[Blocks.IndexOf(block) - 1].Col == block.Col - 1 &&
                                //       Blocks[Blocks.IndexOf(block)].Row == block.Row)
                                //    {
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) - 1].Visual);
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) - 1].Overlay);

                                //        if (!BlocksToRemove.Contains(Blocks[Blocks.IndexOf(block) - 1]))
                                //        {
                                //            BlocksToRemove.Add(Blocks[Blocks.IndexOf(block) - 1]);

                                //            _points++;
                                //        }
                                //    }
                                //}

                                // check up
                                if(Blocks.IndexOf(blockList) - 1 >= 0)
                                    foreach(var blockAbove in Blocks[Blocks.IndexOf(blockList) - 1])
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

                                //if (Blocks.IndexOf(block) > BlockColumnAmount)
                                //{
                                //    if (Blocks[Blocks.IndexOf(block) - BlockColumnAmount].Row == block.Row - 1 &&
                                //       Blocks[Blocks.IndexOf(block)].Col == block.Col)
                                //    {
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) - BlockColumnAmount].Visual);
                                //        GameArea.Remove(Blocks[Blocks.IndexOf(block) - BlockColumnAmount].Overlay);

                                //        if (!BlocksToRemove.Contains(Blocks[Blocks.IndexOf(block) - BlockColumnAmount]))
                                //        {
                                //            BlocksToRemove.Add(Blocks[Blocks.IndexOf(block) - BlockColumnAmount]);

                                //            _points++;
                                //        }
                                //    }
                                //}

                                GameArea.Remove(block.Visual);
                                GameArea.Remove(block.Overlay);

                                if (!BlocksToRemove.Contains(block))
                                {
                                    // TODO: Fix interaction with grid positions, (block.Col and block.Row)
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


                        ScoreLabel.Text = $"Blocks Left: {BlockColumnAmount * 4 - _points}";

                        if (_points >= 6)
                        {
                            Ball.GoFasterHarder();
                        }
                        else
                        {
                            Ball.GoFaster();
                        }
                    }
                }

                blocksLeft = Blocks[0].Count + Blocks[1].Count + Blocks[2].Count + Blocks[3].Count;
            }

            // Check each row if theres a block that needs removing
            foreach (var blockToRemove in BlocksToRemove)
            {
                if (Blocks[0].Contains(blockToRemove))
                    Blocks[0].Remove(blockToRemove);
                if (Blocks[1].Contains(blockToRemove))
                    Blocks[1].Remove(blockToRemove);
                if (Blocks[2].Contains(blockToRemove))
                    Blocks[2].Remove(blockToRemove);
                if (Blocks[3].Contains(blockToRemove))
                    Blocks[3].Remove(blockToRemove);
            }

            //foreach (var block in BlocksToRemove)
            //    Blocks.Remove(block);

            BlocksToRemove.Clear();

            if (blocksLeft == 0 && _gamePlaying)
            {
                _isGameWin = true;
                RestartGame();
            }

            // Move the ball
            Ball.Slide();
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
            // Start the timer so the game begins.
            ScoreLabel.IsVisible = true;
            TimeAndHighScore.IsVisible = true;
            _isGameOver = false;
            RestartGame();
            _timeSpent = 0;
            ScoreLabel.Text = $"Blocks left: {BlockColumnAmount * 4}";
            GameTimer.Start();
            GameSpent.Start();
            StartLabel.IsVisible = false;
            PauseButton.IsVisible = true;
            _gamePlaying = true;
            // TODO: Re-add blocks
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
            Ball.SlowDown(false);
            Ball.RestartBallPos();
            Paddle.RestartPaddlePos();
            // Clear blocks
            foreach (var blockList in Blocks)
            {
                foreach (var block in blockList)
                {
                    if (block.Visual != null)
                        GameArea.Remove(block.Visual);
                    if (block.Overlay != null)
                        GameArea.Remove(block.Overlay);
                }

                blockList.Clear();
            }

            // On failure
            if (_isGameOver)
            {
                _strikes = 0;
                GameTitle.Text = "Game Over!";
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

                _isGameOver = false;
            }
            // On success
            else if (_isGameWin)
            {
                _strikes = 0;
                StartLabel.IsVisible = true;
                
                if (_timeSpent < _bestScore1 && _level == 1)
                {
                    _bestScore1 = _timeSpent;
                    // Preferences.Default.Set("HighScore1", _bestScore1);
                }

                if (_timeSpent < _bestScore2 && _level == 2)
                {
                    _bestScore2 = _timeSpent;
                    // Preferences.Default.Set("HighScore2", _bestScore2);
                }

                if (_timeSpent < _bestScore3 && _level == 3)
                {
                    _bestScore3 = _timeSpent;
                    // Preferences.Default.Set("HighScore3", _bestScore3);
                }
                
                switch (_level)
                {
                    case 1:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore1}";
                        _level++;
                        if(_levelUnlocked == 1)
                            _levelUnlocked = _level;
                        
                        HighestScore.Text =  $"Level 2 Shortest Time: {_bestScore2}";
                        break;
                    case 2:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore2}";
                        _level++;
                        if (_levelUnlocked == 2)
                            _levelUnlocked = _level;
                        
                        HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";
                        break;
                    case 3:
                        MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore3}";
                        _levelUnlocked = _level;
                        
                        HighestScore.Text = $"Level 3 Shortest Time: {_bestScore3}";
                        break;
                }

                // Preferences.Default.Set("LevelUnlocked", _levelUnlocked);
                UnlockLevels();
                _ = SaveSettings(false);
                _isGameWin = false;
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
            AbsoluteLayout.SetLayoutBounds(Ball.BallVisual, Ball.BallBounds);
            AbsoluteLayout.SetLayoutBounds(Ball.BallShadingVisual, Ball.BallBounds);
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


                blocksLeft = Blocks[0].Count + Blocks[1].Count + Blocks[2].Count + Blocks[3].Count;
            }

            foreach (var blockList in blocksItem)
            {
                foreach(var block in blockList)
                {
                    switch(_level)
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
            Ball.SlowDown(blocksLeft <= BlockColumnAmount * 2);
        }

        private void PlayPaddleBonk()
        {
            if(_isSoundEnabled)
                _paddleSound?.Play();
        }

        private void Settings_Clicked(object? sender, TappedEventArgs tappedEventArgs)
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
                // Preferences.Default.Set("Sound", _isSoundEnabled);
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
                    _ = LoadSettings();
                    Settings2.Text = "Data Deleted!";
                }
            }
            else if(sender == SettingsExit)
            {
                SettingsMenu.IsVisible = false;
                Settings.IsVisible = true;
                LevelSelect1.IsVisible = true;
                LevelSelect2.IsVisible = true;
                LevelSelect3.IsVisible = true;
                MessageLabel.IsVisible = true;
                LevelTimings.IsVisible = true;
            }

            _ = SaveSettings(true);
        }

        private void ColourSelected(object sender, EventArgs eventArgs)
        {
            var colourPicker = (Picker)sender;
            var isBallOrGame = sender == Settings3;
            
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
                    
                    case (0, false):    // Blue
                        GameColourPrimary = Color.FromRgb(100, 149, 237);
                        GameColourSecondary = Color.FromRgb(0, 0, 128);
                        GameColourTertiaryActive = Color.FromRgb(72, 61, 139);
                        GameColourTertiaryInactive = Color.FromRgb(47, 79, 79);
                        break;
                    case (1, false):    // Green
                        GameColourPrimary = Color.FromRgb(100, 237, 149);
                        GameColourSecondary = Color.FromRgb(0, 128, 0);
                        GameColourTertiaryActive = Color.FromRgb(72, 139, 61);
                        GameColourTertiaryInactive = Color.FromRgb(79, 79, 47);
                        break;
                    case (2, false):    // Red
                        GameColourPrimary = Color.FromRgb(237, 149, 100);
                        GameColourSecondary = Color.FromRgb(128, 0, 0);
                        GameColourTertiaryActive = Color.FromRgb(139, 61, 72);
                        GameColourTertiaryInactive = Color.FromRgb(79, 47, 79);
                        break;
                }
                
                _ = SaveSettings(true);

                // if (isBallOrGame)
                //     Preferences.Default.Set("BallColour", BallColour);
                // else
                // {
                //     Preferences.Default.Set("PrimaryColour", GameColourPrimary);
                //     Preferences.Default.Set("SecondaryColour", GameColourSecondary);
                //     Preferences.Default.Set("TertiaryActiveColour", GameColourTertiaryActive);
                //     Preferences.Default.Set("TertiaryInactiveColour", GameColourTertiaryInactive);
                // }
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

        private void UnlockLevels()
        {
            // TODO: Fix levels not saving properly
            switch (_levelUnlocked)
            {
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

        private async Task LoadSettings()
        {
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
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
            }
            else
            {
                try
                {
                    // Changed code to access default file in /resources/raw/
                    using var unreadJson = await FileSystem.OpenAppPackageFileAsync(DefaultSettingsFile);
                    using var reader = new StreamReader(unreadJson);
                    var json = await reader.ReadToEndAsync();
                    var loadedData = JsonSerializer.Deserialize<GameData>(json);
                    if (loadedData != null)
                    {
                        _settings = loadedData;
                    }

                    unreadJson.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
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
            //Ball.BallVisual.Source = BallColour;

            if (_settings.GameColourPrimaryValues != null)
                GameColourPrimary = Color.FromRgb(_settings.GameColourPrimaryValues[0],
                    _settings.GameColourPrimaryValues[1], _settings.GameColourPrimaryValues[2]);
            
            if (_settings.GameColourSecondaryValues != null)
                GameColourSecondary = Color.FromRgb(_settings.GameColourSecondaryValues[0], 
                    _settings.GameColourSecondaryValues[1], _settings.GameColourSecondaryValues[2]);
            
            if (_settings.GameColourTertiaryActiveValues != null)
                GameColourTertiaryActive = Color.FromRgb(_settings.GameColourTertiaryActiveValues[0], 
                    _settings.GameColourTertiaryActiveValues[1],  _settings.GameColourTertiaryActiveValues[2]);
            
            if(_settings.GameColourTertiaryInactiveValues != null)
                GameColourTertiaryInactive = Color.FromRgb(_settings.GameColourTertiaryInactiveValues[0], 
                    _settings.GameColourTertiaryInactiveValues[1],  _settings.GameColourTertiaryInactiveValues[2]);
        }

        private async Task SaveSettings(bool settingsOrScore)
        {
            if (!settingsOrScore)
            {
                _settings.HighScore1 = _bestScore1;
                _settings.HighScore2 = _bestScore2;
                _settings.HighScore3 = _bestScore3;
                _settings.LevelUnlocked = _levelUnlocked;
            }
            else
            {
                _settings.IsSoundEnabled = _isSoundEnabled;

                _settings.BallColour = BallColour;

                if (GameColourPrimary != null)
                {
                    GameColourPrimary.ToRgb(out byte PrimaryRed, out byte PrimaryGreen, out byte PrimaryBlue);

                    _settings.GameColourPrimaryValues =
                        [PrimaryRed, PrimaryGreen, PrimaryBlue];
                }

                if (GameColourSecondary != null)
                {
                    GameColourSecondary.ToRgb(out byte SecondaryRed, out byte SecondaryGreen, out byte SecondaryBlue);

                    _settings.GameColourSecondaryValues =
                        [SecondaryRed, SecondaryGreen, SecondaryBlue];
                }

                if (GameColourTertiaryActive != null)
                {
                    GameColourTertiaryActive.ToRgb(out byte TertiaryActiveRed, out byte TertiaryActiveGreen, out byte TertiaryActiveBlue);

                    _settings.GameColourTertiaryActiveValues =
                        [TertiaryActiveRed, TertiaryActiveGreen, TertiaryActiveBlue];
                }

                if (GameColourTertiaryInactive != null)
                {
                    GameColourTertiaryInactive.ToRgb(out byte TertiaryInactiveRed, out byte TertiaryInactiveGreen, out byte TertiaryInactiveBlue);

                    _settings.GameColourTertiaryInactiveValues =
                        [TertiaryInactiveRed, TertiaryInactiveGreen, TertiaryInactiveBlue];
                }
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

        // private void LoadPreferences()
        // {
        //     _bestScore1 = Preferences.Default.Get("HighScore1", 999);
        //     _bestScore2 = Preferences.Default.Get("HighScore2", 999);
        //     _bestScore3 = Preferences.Default.Get("HighScore3", 999);
        //
        //     _levelUnlocked = Preferences.Default.Get("LevelUnlocked", 1);
        //     _isSoundEnabled = Preferences.Default.Get("Sound", true);
        //     Settings1.Text = _isSoundEnabled ? "Disable Sound" : "Enable Sound";
        //
        //     HighestScore.Text = $"Level 1 Shortest Time: {_bestScore1} seconds";
        //
        //     LevelTimings.Text = $"Level 1 Shortest Time: {_bestScore1} seconds\n" +
        //                         $"Level 2 Shortest Time: {_bestScore2} seconds\n" +
        //                         $"Level 3 Shortest Time: {_bestScore3} seconds";
        //     
        //     // Ball Colour
        //     BallColour = Preferences.Default.Get("BallColour", "ball_r.png");
        //     
        //     GameColourPrimary = Preferences.Default.Get("PrimaryColour", Color.FromRgba(100, 149, 237, 255));
        //     GameColourSecondary = Preferences.Default.Get("SecondaryColour", Color.FromRgba(0, 0, 128, 255));
        //     GameColourTertiaryActive =  Preferences.Default.Get("TertiaryActiveColour", Color.FromRgba(72, 61, 139, 255));
        //     GameColourTertiaryInactive = Preferences.Default.Get("TertiaryInactiveColour" , Color.FromRgba(47, 79, 79, 255));
        // }
    }
}