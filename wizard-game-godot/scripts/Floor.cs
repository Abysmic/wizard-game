using Godot;


public partial class Floor : StaticBody2D
{
    public override void _Draw()
    {
        DrawRect(
            new Rect2(-400, -20, 800, 40),
            Colors.DarkSlateGray
        );
    }
}
