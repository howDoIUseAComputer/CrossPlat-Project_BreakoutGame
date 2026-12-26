namespace BreakoutProj;

public class GameData
{
    public int HighScore1 { get; set; }
    public int HighScore2 { get; set; }
    public int HighScore3 { get; set; }

    public int LevelUnlocked { get; set; }
    public bool IsSoundEnabled { get; set; }

    public string? BallColour { get; set; }
    public List<float>? GameColourPrimaryValues;
    public List<float>? GameColourSecondaryValues;
    public List<float>? GameColourTertiaryActiveValues;
    public List<float>? GameColourTertiaryInactiveValues;
}

