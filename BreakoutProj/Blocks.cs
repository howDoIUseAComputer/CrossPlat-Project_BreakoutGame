namespace BreakoutProj;

public class Block(double x, double y, string blockColour)
{
    private double X { get; } = x;
    private double Y { get; } = y;
    private static double Width => 32;
    private static double Height => 16;
    public Image Visual { get; private set; } = new()
    {
        Source = blockColour,
        WidthRequest = Width,
        HeightRequest = Height,
        Aspect = Aspect.Fill,
        ZIndex = 3,
        InputTransparent = true
    };
    
    // This doesn't move, so I'm not sure why this is required
    public Rect Bounds => new (X, Y, Width, Height);
    private Rect BlockHitBox => new (X, Y, Width, Height);
    
    public Rect GetBlockHitBox()
    {
        return BlockHitBox;
    }
}