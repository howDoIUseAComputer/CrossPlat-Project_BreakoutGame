namespace BreakoutProj;

public partial class MainPage : ContentPage
{
    private bool _gamePlaying, _isGameOver, _isGameWin;

    private int _points, _timeSpent, _bestScore, _strikes = 0;
    private int BlockColumnAmount { get; }
    private const int PointerOffset = 100, BlockXOffset = 36, BlockYOffset = 16;

    private IDispatcherTimer GameTimer { get; } // created in MainPage()
    private IDispatcherTimer GameSpent { get; } // For measuring the time in seconds
    private Paddle Paddle { get; }
    private Ball Ball { get; }
    private List<Block> Blocks { get; }
    private List<Block> BlocksToRemove { get; }
    private List<Block> BlocksToAdd { get; }
    
    public Rect StartSceneSize { get; set; }

public MainPage()
    {
        InitializeComponent();
        StartLabel.BindingContext = this;
        
        // Check device format (Mobile or PC) and set screenspace accordingly
        if (DeviceTypeFinder.FindDeviceFormat() == 0)
        {
            GameArea.WidthRequest = 790;
            GameArea.HeightRequest = 450;
            // MessageLabel.Text = "You are playing on: PC";

            StartSceneSize = new Rect(0, 0, GameArea.WidthRequest, GameArea.HeightRequest);
            AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);
            
            BlockColumnAmount = 22;
        }
        else if (DeviceTypeFinder.FindDeviceFormat() == 1)
        {
            GameArea.WidthRequest = 360;
            GameArea.HeightRequest = 640;
            // MessageLabel.Text = "You are playing on: Mobile";
            
            StartSceneSize = new Rect(0, 0, GameArea.WidthRequest, GameArea.HeightRequest);
            AbsoluteLayout.SetLayoutBounds(StartLabel, StartSceneSize);
            
            BlockColumnAmount = 10;
        }
        
        // Make paddle
        Paddle = new Paddle(150, GameArea.HeightRequest-64);
        GameArea.Children.Add(Paddle.Visual);
        UpdatePaddleVisual();

        // Make ball
        Ball = new Ball(GameArea.WidthRequest/2,
            GameArea.HeightRequest/2,
            GameArea.WidthRequest,
            GameArea.HeightRequest,
            Paddle.GetPaddleHitBox,
            BallMiss
            );
        GameArea.Children.Add(Ball.BallVisual);
        GameArea.Children.Add(Ball.BallShadingVisual);
        UpdateBallVisual();
        
        // Make blocks
        Blocks = new List<Block>();
        BlocksToRemove = new List<Block>();
        BlocksToAdd = new List<Block>();
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < BlockColumnAmount; j++)
            {
                switch (i)
                {
                    case 0:
                        Blocks.Add(new Block(0 + j * BlockXOffset,
                            8 + i * BlockYOffset,
                            "Block0.png",
                            Ball.GetBallHitBox));
                        break;
                    case 1:
                        Blocks.Add(new Block(0 + j * BlockXOffset,
                            8 + i * BlockYOffset,
                            "Block1.png",
                            Ball.GetBallHitBox));
                        break;
                    case 2:
                        Blocks.Add(new Block(0 + j * BlockXOffset,
                            8 + i * BlockYOffset,
                            "Block2.png",
                            Ball.GetBallHitBox));
                        break;
                    case 3:
                        Blocks.Add(new Block(0 + j * BlockXOffset,
                            8 + i * BlockYOffset,
                            "Block3.png",
                            Ball.GetBallHitBox));
                        break;
                }
            }
        }
        foreach (var block in Blocks)
            GameArea.Children.Add(block.Visual);
        UpdateBlockVisual();
        
        // Make timer
        GameTimer = Dispatcher.CreateTimer();
        GameTimer.Interval = TimeSpan.FromMilliseconds(20);
        GameTimer.Tick += TimerTick;
        
        // Make timer 2
        GameSpent = Dispatcher.CreateTimer();
        GameSpent.Interval = TimeSpan.FromSeconds(1);
        GameSpent.Tick += TimerTick2;

        // Load Best Score
        LoadBestScore();
    }

    private void GameArea_Tapped(object sender, TappedEventArgs e)
    {
        // Start the game
        if (!_gamePlaying)
            StartGame();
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
        foreach (var block in Blocks)
        {
            if (block.IsColliding())
            {
                Ball.BounceNow();
                GameArea.Remove(block.Visual);
                BlocksToRemove.Add(block);

                _points++;
                ScoreLabel.Text = $"Blocks Left: {BlockColumnAmount*4-_points}";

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
        
        if (BlocksToAdd.Count == BlockColumnAmount*4)
        {
            _isGameWin = true;
            RestartGame();
        }

        foreach (var block in BlocksToRemove)
        {
            Blocks.Remove(block);
            BlocksToAdd.Add(block);
        }
        BlocksToRemove.Clear();
        
        // Move the ball
        Ball.Slide();
        // Update the ball
        UpdateBallVisual();

        // DEBUG CODE
        // TimeSpent.Text = $"X: {Ball.GetXPos()}, Y: {Ball.GetYPos()}";
        // HighestScore.Text = $"XV: {Ball.GetXVel()}, YV: {Ball.GetYVel()}";
    }

    private void TimerTick2(object? sender, EventArgs e)
    {
        // Time Spent
        _timeSpent++;
        TimeSpent.Text =  $"Time: {_timeSpent}";
    }

    private void GameArea_Pointer(object sender, PointerEventArgs e)
    {
        var whereIsPoint = e.GetPosition(GameArea);
        if(whereIsPoint != null)
            Paddle.Slide(whereIsPoint.Value.X - PointerOffset);
        UpdatePaddleVisual();
    }

    private void StartGame()
    {
        // Start the timer so the game begins.
        _isGameOver = false;
        RestartGame();
        _timeSpent = 0;
        GameTimer.Start();
        GameSpent.Start();
        StartLabel.IsVisible = false;
        _gamePlaying = true;
        foreach (var block in BlocksToAdd)
        {
            Blocks.Add(block);
            GameArea.Children.Add(block.Visual);
        }
        BlocksToAdd.Clear();

        UpdateBlockVisual();
    }

    private void RestartGame()
    {
        if (_timeSpent < _bestScore && _points == BlockColumnAmount*4)
        {
            _bestScore = _timeSpent;
            Preferences.Default.Set("HighScore", _bestScore);
            HighestScore.Text = $"Shortest Time: {_bestScore}";
        }

        _points = 0;
        ScoreLabel.Text = $"Score: 0";
        _gamePlaying = false;
        GameTimer.Stop();
        GameSpent.Stop();
        Ball.RestartBallPos();
        Paddle.RestartPaddlePos();
        
        if (_isGameOver)
        {
            _strikes = 0;
            StartLabel.IsVisible = true;
            MessageLabel.Text = $"Game Over!\nnShortest Time: {_bestScore}";
            
            _isGameOver = false;
        }
        else if (_isGameWin)
        {
            _strikes = 0;
            StartLabel.IsVisible = true;
            MessageLabel.Text = $"You Win!\nShortest Time: {_bestScore}";

            _isGameWin = false;
        }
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
        foreach (var block in Blocks)
        {
            AbsoluteLayout.SetLayoutBounds(block.Visual, block.Bounds);
        }
    }

    private int BallMiss()
    {
        if(Ball.GetYVel() <= 20)
            _strikes++;
        if (_strikes >= 3)
        {
            _isGameOver = true;
            RestartGame();
        }
        
        // Total Blocks Calculated by BlockColumnAmount * 4 / 2, thus can be shortened to BlockColumnAmount*2
        Ball.SlowDown(Blocks.Count <= BlockColumnAmount*2);

        return 0;
    }

    private void LoadBestScore()
    {
        _bestScore = Preferences.Default.Get("HighScore", 999);
        HighestScore.Text = $"Shortest Time: {_bestScore} seconds";
    }
}