using Godot;

// Handles the player's placeholder rendering.
public partial class PlayerVisuals : Node2D
{
    [Export] public float StandingRadius = 12.0f;
    [Export] public float CrouchingRadius = 6.0f; 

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
        float radius = _wasCrouching ? CrouchingRadius : StandingRadius;

        // Keep the bottom of the circle at the same level.
        float offset = StandingRadius - radius;

        DrawCircle(new Vector2(0, offset), radius, Colors.White);
    }
}
