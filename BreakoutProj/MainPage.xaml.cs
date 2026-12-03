namespace BreakoutProj;

public partial class MainPage : ContentPage
{
    private bool _gamePlaying = false;
    private bool _ballMoving = false;

    private int _points;
    private int _timeLeft;
    private int _bestScore;

    private IDispatcherTimer _gameTimer = null!;   // created in InitialiseTimer()
    private Random _random = new Random();

    public MainPage()
    {
        InitializeComponent();

        SetupScreenSpace();
        InitialiseTimer();
        LoadBestScore();
    }

    private void InitialiseTimer()
    {
        _gameTimer = Dispatcher.CreateTimer();
        _gameTimer.Interval = TimeSpan.FromSeconds(1);
        _gameTimer.Tick += TimerTick;
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        MoveBall();
        
        _timeLeft++;
    
        TimeLbl.Text = $"Time: {_timeLeft}";
    
        if (_timeLeft <= 0)
        {
            EndGame();
        }
    }

    private void SetupScreenSpace()
    {
        if (DeviceTypeFinder.FindDeviceFormat() == 0)
        {
            
        }
        else if (DeviceTypeFinder.FindDeviceFormat() == 1)
        {
            
        }
    }

    private async void StartBtn_Clicked(object sender, EventArgs e)
    {
        await StartGame();
    }

    private async Task StartGame()
    {
        _points = 0;
        _timeLeft = 30;

        ScoreLbl.Text = $"Points: {_points}";
        TimeLbl.Text = $"Time: {_timeLeft}";

        // GoalKeeper.TranslationX = 0;
        // GoalKeeper.TranslationY = 0;
        // GoalKeeper.Scale = 1;
        // GoalKeeper.Rotation = 0;
        // _goaliePosition = "centre";

        // FootballImg.TranslationX = 0;
        // FootballImg.TranslationY = 0;
        // FootballImg.Scale = 1;
        // FootballImg.Rotation = 0;

        // ControlGrid.IsVisible = true;
        StartBtn.IsVisible = false;

        _gamePlaying = true;

        InitialiseTimer();
        _gameTimer.Start();

        // --- This part is already written for you (see Section 4) ---

        // await AnimateGoalKeeper();

        // while (_ballMoving)
        // {
        //     await Task.Delay(50);
        // }

        StartBtn.IsVisible = true;
    }

    // private async void ShootButton_Clicked(object sender, EventArgs e)
    // {
    //     Button btn = (Button)sender;
    //
    //     if (!_gamePlaying || _ballMoving)
    //         return;
    //
    //     switch (btn.Text)
    //     {
    //         case "Shoot Left":
    //             await MoveBall("left");
    //             break;
    //
    //         case "Shoot Centre":
    //             await MoveBall("centre");
    //             break;
    //
    //         case "Shoot Right":
    //             await MoveBall("right");
    //             break;
    //     }
    // }

    private async Task MoveBall()
    {
        _ballMoving = true;
    
        // await BallImg.TranslateToAsync(GetOffsetX(direction), -350, 750);
    
        if (!_gamePlaying)
        {
            await BallImg.TranslateToAsync(0, -50, 300);
            BallImg.Scale = 1;
            BallImg.Rotation = 0;
            _ballMoving = false;    
            return;
        }
        
        // TODO: Add collision detection
        
    
        _ballMoving = false;
    }

    // private async Task AnimateGoalKeeper()
    // {
    //     while (_gamePlaying)
    //     {
    //         int randPos = _random.Next(3);
    //
    //         _goaliePosition = "moving";
    //
    //         await GoalKeeper.TranslateToAsync(GetOffsetX(_directions[randPos]), 0, 400);
    //
    //         _goaliePosition = _directions[randPos];
    //
    //         // The goalkeeper stays where it is for a moment.
    //         // (This also stops the loop from spinning too quickly.)
    //         await Task.Delay(500);
    //     }
    // }

    // private async Task ScoreGoal()
    // {
    //     // TODO: Increase the score and update the label.
    //
    //     // FeedbackLbl.Text = "GOAL!";
    //     FeedbackLbl.IsVisible = true;
    //
    //     await Task.Delay(500);
    //
    //     FeedbackLbl.IsVisible = false;
    // }

    // private async Task SaveShot()
    // {
    //     FeedbackLbl.Text = "SAVED!";
    //     FeedbackLbl.IsVisible = true;
    //
    //     await Task.Delay(500);
    //
    //     FeedbackLbl.IsVisible = false;
    // }

    private void EndGame()
    {
        _gamePlaying = false;
        _gameTimer.Stop();

        // ControlGrid.IsVisible = false;

        if(_points > _bestScore)
            _bestScore = _points;

        // TODO: Display the final score.

    }

    private void LoadBestScore()
    {
        // TODO: Load the saved best score using Preferences.
    }
}