namespace BreakoutProj;

public partial class MainPage : ContentPage
{
    private bool _gamePlaying;
    private bool isGameOver;

    private int _points;
    private int _timeLeft;
    private int _bestScore;
    private const int _pointerOffset = 100;

    private IDispatcherTimer _gameTimer { get; }   // created in InitialiseTimer()
    private Paddle paddle;
    private Ball ball;

    public MainPage()
    {
        InitializeComponent();

        paddle = new Paddle(150, 600);
        GameArea.Children.Add(paddle.Visual);
        UpdatePaddleVisual();

        ball = new Ball(25, 25);
        GameArea.Children.Add(ball.Visual);
        UpdateBallVisual();

        SetupScreenSpace();

        _gameTimer = Dispatcher.CreateTimer();
        _gameTimer.Interval = TimeSpan.FromMilliseconds(20);
        _gameTimer.Tick += TimerTick;

        LoadBestScore();
    }

    private void SetupScreenSpace()
    {
        if (DeviceTypeFinder.FindDeviceFormat() == 0)
        {
            GameArea.WidthRequest = 800;
            GameArea.HeightRequest = 450;
        }
        else if (DeviceTypeFinder.FindDeviceFormat() == 1)
        {
            GameArea.WidthRequest = 450;
            GameArea.HeightRequest = 800;
        }
    }

    private void GameArea_Tapped(object sender, TappedEventArgs e)
    {
        // Start the game
        if (!_gamePlaying)
            StartGame();
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        ball.Slide();
        // ball.Bounce();
        UpdateBallVisual();
    }

    private void GameArea_Pointer(object sender, PointerEventArgs e)
    {
        Point? whereIsPoint = e.GetPosition(GameArea);
        paddle.Slide(whereIsPoint.Value.X - _pointerOffset);
        UpdatePaddleVisual();
    }

    private void StartGame()
    {
        // Start the timer so the game begins.
        RestartGame();
        _gameTimer?.Start();
        MessageLabel.IsVisible = false;
        _gamePlaying = true;
        isGameOver = false;
    }

    private void RestartGame()
    {
        _gamePlaying = false;
        _gameTimer.Stop();
        

        if(_points > _bestScore)
            _bestScore = _points;

        // TODO: Display the final score.

    }

    private void UpdatePaddleVisual()
    {
        AbsoluteLayout.SetLayoutBounds(paddle.Visual, paddle.Bounds);
    }

    private void UpdateBallVisual()
    {
        AbsoluteLayout.SetLayoutBounds(ball.Visual, ball.Bounds);
    }

    private void LoadBestScore()
    {
        // TODO: Load the saved best score using Preferences.
    }
}