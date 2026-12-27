namespace BreakoutProj;

public class GameData
{
    public int HighScore1 { get; set; }
    public int HighScore2 { get; set; }
    public int HighScore3 { get; set; }

    public byte LevelUnlocked { get; set; }
    public bool IsSoundEnabled { get; set; }

    public string? BallColour { get; set; }
    public List<byte>? GameColourPrimaryValues { get; set; }
    public List<byte>? GameColourSecondaryValues { get; set; }
    public List<byte>? GameColourTertiaryActiveValues { get; set; }
    public List<byte>? GameColourTertiaryInactiveValues { get; set; }
}

