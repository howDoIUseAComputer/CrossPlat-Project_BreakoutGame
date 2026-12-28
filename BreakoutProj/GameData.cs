namespace BreakoutProj;

public class GameData
{
    public short HighScore1 { get; set; } = 999;
    public short HighScore2 { get; set; } = 999;
    public short HighScore3 { get; set; } = 999;

    public byte LevelUnlocked { get; set; } = 1;
    public bool IsSoundEnabled { get; set; } = true;

    public string? BallColour { get; set; } = "ball_r.png";
    public List<byte>? GameColourPrimaryValues { get; set; } = [100, 149, 237];
    public List<byte>? GameColourSecondaryValues { get; set; } = [0, 0, 128];
    public List<byte>? GameColourTertiaryActiveValues { get; set; } = [72, 61, 139];
    public List<byte>? GameColourTertiaryInactiveValues { get; set; } = [47, 79, 79];

    public bool IsFileLoaded = false;
}

