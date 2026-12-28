namespace BreakoutProj;

public class GameData
{
    public short HighScore1 { get; set; }
    public short HighScore2 { get; set; }
    public short HighScore3 { get; set; }

    public byte LevelUnlocked { get; set; }
    public bool IsSoundEnabled { get; set; }

    public string? BallColour { get; set; }
    public List<byte>? GameColourPrimaryValues { get; set; }
    public List<byte>? GameColourSecondaryValues { get; set; }
    public List<byte>? GameColourTertiaryActiveValues { get; set; }
    public List<byte>? GameColourTertiaryInactiveValues { get; set; }
}

