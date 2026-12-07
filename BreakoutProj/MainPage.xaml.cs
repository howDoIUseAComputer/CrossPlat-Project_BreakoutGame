namespace BreakoutProj;

public partial class MainPage : ContentPage
{
    private bool _gamePlaying = false;
    private bool isGameOver = false;

    private int _points;
    private int _timeLeft;
    private int _bestScore;

    private IDispatcherTimer _gameTimer = null!;   // created in InitialiseTimer()
    private Paddle paddle;

    public MainPage()
    {
        InitializeComponent();

        paddle = new Paddle(65, 250);
        GameArea.Children.Add(paddle.Visual);
        UpdatePaddleVisual();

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
            TheLayout.WidthRequest = 800;
            TheLayout.HeightRequest = 450;
        }
        else if (DeviceTypeFinder.FindDeviceFormat() == 1)
        {
            TheLayout.WidthRequest = 450;
            TheLayout.HeightRequest = 800;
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
        
    }

    public void GameArea_Pointer(object sender, PointerEventArgs e)
    {
        paddle.Slide();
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

        // ControlGrid.IsVisible = false;

        if(_points > _bestScore)
            _bestScore = _points;

        // TODO: Display the final score.

    }

    private void UpdatePaddleVisual()
    {
        AbsoluteLayout.SetLayoutBounds(paddle.Visual, paddle.Bounds);
    }

    private void LoadBestScore()
    {
        // TODO: Load the saved best score using Preferences.
    }
}