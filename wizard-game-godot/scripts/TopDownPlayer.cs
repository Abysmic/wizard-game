using Godot;

// Handles player movement in the top-down world.
public partial class TopDownPlayer : CharacterBody2D
{
    [Export] public float MoveSpeed = 120.0f;
    [Export] public float Acceleration = 1200.0f;
    [Export] public float Deceleration = 1600.0f;

    // Updates movement every physics tick.
    // delta: Time since the previous physics tick (seconds).
    public override void _PhysicsProcess(double delta)
    {
        // x: -1 (left) to 1 (right), y: -1 (up) to 1 (down).
        // GetVector keeps diagonal movement the same speed as straight movement.
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        Vector2 targetVelocity = direction * MoveSpeed;

        // Speed up while there is input, slow down when there isn't.
        float rate = direction != Vector2.Zero ? Acceleration : Deceleration;

        Velocity = Velocity.MoveToward(targetVelocity, rate * (float)delta);

        MoveAndSlide();
    }
}