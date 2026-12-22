namespace BreakoutProj;

public class Block(double x,
    double y,
    string blockColour,
    Func<Rect> getBallHitBox)
{
    private double X { get; } = x;
    private double Y { get; } = y;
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
    
    // Bounds is needed for adding to AbsoluteLayout, even though this doesn't move
    public Rect Bounds => new (X, Y, Width, Height);
    private Rect BlockHitBox => new (X, Y, Width, Height);

    public int blockType = rand.Next(0, 3); // 0 = normal, 1 = explosive (kinda), 2 = Strong

    public bool IsColliding()
    {
        return BlockHitBox.IntersectsWith(getBallHitBox());
    }

    // TODO: Make another sprite for a "Strong" block type and "Explosive" block type (use overlayed image)
    public void changeBlockType(int blockTypeIn)
    {
        blockType = blockTypeIn;
    }
}