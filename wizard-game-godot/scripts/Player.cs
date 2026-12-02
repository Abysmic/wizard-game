
using Godot;

// Handles player movement, physics and rendering.
public partial class Player : CharacterBody2D
{
    [Export] public float MoveSpeed = 200.0f;
    [Export] public float JumpForce = 400.0f;
    [Export] public float Gravity = 980.0f;
    [Export] public float CrouchSpeed = 80.0f;

    private bool _isCrouching = false;

    // Updates player movement every physics tick.
    // delta: Time since the previous physics tick (seconds).
    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity when airborne.
        if (!IsOnFloor())
        {
            velocity.Y += Gravity * (float)delta; // v = u + at
        }

        // Allow crouching only when grounded.
        _isCrouching = Input.IsActionPressed("crouch") && IsOnFloor();

        // Allow jumping only when grounded and not crouching.
        if (Input.IsActionJustPressed("jump") && IsOnFloor() && !_isCrouching)
        {
            velocity.Y = -JumpForce;
        }

        // Horizontal input: -1 (left), 0 (idle), 1 (right).
        float direction = Input.GetAxis("move_left", "move_right");

        float speed = _isCrouching ? CrouchSpeed : MoveSpeed;

        velocity.X = direction * speed;

        // Apply movement and resolve collisions.
        Velocity = velocity;
        MoveAndSlide();

        QueueRedraw();
    }

    // Renders the placeholder character.
    // Crouching changes the visual size, not the collision shape.
    public override void _Draw()
    {
        float radius = _isCrouching ? 6.0f : 12.0f;

        // Keep the bottom of the circle at floor level.
        float offset = 12.0f - radius;

        DrawCircle(new Vector2(0, offset), radius, Colors.White);
    }
}
