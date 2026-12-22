using Godot;

// Handles player movement in the top-down world.
public partial class TopDownPlayer : CharacterBody2D
{
    [Export] public float MoveSpeed = 120.0f;
    [Export] public float Acceleration = 1200.0f;
    [Export] public float Deceleration = 1600.0f;

    private Sprite2D _sprite = null!;
    private Texture2D _facingDown = null!;
    private Texture2D _facingDownRight = null!;
    private Texture2D _facingRight = null!;
    private Texture2D _facingUpRight = null!;
    private Texture2D _facingUp = null!;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _facingDown = GD.Load<Texture2D>("res://assets/sprites/wizard_facing_down.png");
        _facingDownRight = GD.Load<Texture2D>("res://assets/sprites/wizard_facing_down_right.png");
        _facingRight = GD.Load<Texture2D>("res://assets/sprites/wizard_facing_right.png");
        _facingUpRight = GD.Load<Texture2D>("res://assets/sprites/wizard_facing_up_right.png");
        _facingUp = GD.Load<Texture2D>("res://assets/sprites/wizard_facing_up.png");
    }

    // Updates movement every physics tick.
    // delta: Time since the previous physics tick (seconds).
    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        Vector2 targetVelocity = direction * MoveSpeed;

        // Speed up while there is input, slow down when there isn't.
        float rate = direction != Vector2.Zero ? Acceleration : Deceleration;

        Velocity = Velocity.MoveToward(targetVelocity, rate * (float)delta);

        MoveAndSlide();

        UpdateSpriteDirection(direction);
    }

    private void UpdateSpriteDirection(Vector2 direction)
    {
        if (direction == Vector2.Zero)
        {
            return;
        }

        _sprite.FlipH = direction.X < 0.0f;

        if (direction.Y > 0.0f)
        {
            _sprite.Texture = direction.X == 0.0f ? _facingDown : _facingDownRight;
        }
        else if (direction.Y < 0.0f)
        {
            _sprite.Texture = direction.X == 0.0f ? _facingUp : _facingUpRight;
        }
        else
        {
            _sprite.Texture = _facingRight;
        }
    }
}