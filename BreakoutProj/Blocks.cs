namespace BreakoutProj;

public class Block(double x,
    double y,
    string blockColour,
    Func<Rect> getBallHitBox)
{
    public double X { get; } = x;
    public double Y { get; } = y;
    private static double Width => 36;
    private static double Height => 16;
    private static Random rand = new Random();
    public Image Visual { get; private set; } = new()
    {
        Source = blockColour,
        WidthRequest = Width,
        HeightRequest = Height,
        Aspect = Aspect.Fill,
        ZIndex = 3,
        InputTransparent = true
    };
    public Image Overlay { get; private set; } = new()
    {
        WidthRequest = Width,
        HeightRequest = Height,
        Aspect = Aspect.Fill,
        ZIndex = 4,
        InputTransparent = true
    };
    
    // Bounds is needed for adding to AbsoluteLayout, even though this doesn't move
    public Rect Bounds => new (X, Y, Width, Height);
    private Rect BlockHitBox => new (X, Y, Width, Height);

    public int blockType = rand.Next(0, 8); // 0 -> 4 = normal, 5 = explosive (kinda), 6 -> 8 = Strong

    public bool IsColliding()
    {
        return BlockHitBox.IntersectsWith(getBallHitBox());
    }

    // TODO: Make another sprite for a "Strong" block type and "Explosive" block type (use overlayed image)
    public void randomizeBlockType()
    {
        blockType = rand.Next(0, 8);
    }
}