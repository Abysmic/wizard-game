using Godot;

// Handles the player's placeholder rendering.
public partial class PlayerVisuals : Node2D
{
    [Export] public Vector2 StandingSize = new Vector2(20.0f, 24.0f);
    [Export] public Vector2 CrouchingSize = new Vector2(20.0f, 12.0f);

    private Player _player = null!;
    private bool _wasCrouching = false;

    // Initializes the reference to the parent player.
    public override void _Ready()
    {
        _player = GetParent<Player>();
    }

    // Checks whether the player's appearance needs updating.
    // delta: Time since the previous process frame (seconds).
    public override void _Process(double delta)
    {
        if (_player.IsCrouching != _wasCrouching)
        {
            _wasCrouching = _player.IsCrouching;
            QueueRedraw();
        }
    }

    // Renders the placeholder character.
    public override void _Draw()
    {
        Vector2 size = _wasCrouching ? CrouchingSize : StandingSize;

        // Keep the bottom of the box at the same level as when standing.
        float offsetY = (StandingSize.Y - size.Y) / 2.0f;

        DrawRect(new Rect2(-size.X / 2.0f, -size.Y / 2.0f + offsetY, size.X, size.Y), Colors.White);
    }
}
