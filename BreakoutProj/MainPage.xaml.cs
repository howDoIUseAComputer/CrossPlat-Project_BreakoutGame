namespace BreakoutProj;

public partial class MainPage : ContentPage
{
    private bool _gamePlaying = false;
    private bool _ballMoving = false;

    private int _score;
    private int _timeLeft;
    private int _bestScore;

    private IDispatcherTimer _gameTimer = null!;   // created in InitialiseTimer()
    private Random _random = new Random();
    

    public MainPage()
    {
        InitializeComponent();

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
        // TODO: Update the time remaining.

        // TODO: Update the time label.

        // TODO: End the game when the time reaches zero.
    }

    private async void StartBtn_Clicked(object sender, EventArgs e)
    {
        await StartGame();
    }

    private async Task StartGame()
    {
        // TODO: Reset the score and time.

        // TODO: Update the labels.

        // TODO: Put the goalkeeper and the football back where they start
        //       (position, scale and rotation) and set _goaliePosition to "centre".

        // TODO: Show the shooting buttons and hide the start button.

        // TODO: Set the game state to playing.

        // TODO: Start the timer.

        // --- This part is already written for you (see Section 4) ---

        await AnimateGoalKeeper();

        while (_ballMoving)
        {
            await Task.Delay(50);
        }

        StartBtn.IsVisible = true;
    }

    private async Task MoveBall(string direction)
    {
        _ballMoving = true;

        // TEMPORARY TEST CODE - you will delete this in Section 8.
        FeedbackLbl.Text = direction;
        FeedbackLbl.IsVisible = true;
        await Task.Delay(1000);
        FeedbackLbl.IsVisible = false;

        // TODO: Animate the football towards the selected direction.

        // TODO: Check the game is still being played when the ball arrives.

        // TODO: Compare the shot direction with the goalkeeper position.

        // TODO: Call ScoreGoal() or SaveShot().

        // TODO: Reset the football after the shot.

        _ballMoving = false;
    }

    private double GetOffsetX(string direction)
    {
        // TODO: Return how far left or right a position is from the centre.
        return 0;
    }

    private async Task ScorePoint()
    {
        // TODO: Increase the score and update the label.

        FeedbackLbl.Text = "GOAL!";
        FeedbackLbl.IsVisible = true;

        await Task.Delay(500);

        FeedbackLbl.IsVisible = false;
    }

    private async Task SaveShot()
    {
        FeedbackLbl.Text = "SAVED!";
        FeedbackLbl.IsVisible = true;

        await Task.Delay(500);

        FeedbackLbl.IsVisible = false;
    }

    private void EndGame()
    {
        // TODO: Stop the game and timer.

        // TODO: Hide the shooting buttons.

        // TODO: Update the best score if necessary.

        // TODO: Display the final score.
    }

    private void LoadBestScore()
    {
        // TODO: Load the saved best score using Preferences.
    }
}