using Godot;

// Handles player movement in the top-down world.
public partial class TopDownPlayer : CharacterBody2D
{
    [Export] public float MoveSpeed = 120.0f;
    [Export] public float Acceleration = 1200.0f;
    [Export] public float Deceleration = 1600.0f;

    private Sprite2D _sprite = null!;
    private Texture2D _down = null!;
    private Texture2D _downDiagonal = null!;
    private Texture2D _side = null!;
    private Texture2D _upDiagonal = null!;
    private Texture2D _up = null!;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _down = GD.Load<Texture2D>("res://assets/sprites/wizard_1.png");
        _downDiagonal = GD.Load<Texture2D>("res://assets/sprites/wizard_2.png");
        _side = GD.Load<Texture2D>("res://assets/sprites/wizard_3.png");
        _upDiagonal = GD.Load<Texture2D>("res://assets/sprites/wizard_4.png");
        _up = GD.Load<Texture2D>("res://assets/sprites/wizard_5.png");
    }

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

        if (direction == Vector2.Zero)
        {
            return;
        }

        _sprite.FlipH = direction.X < 0.0f;

        if (direction.Y > 0.0f)
        {
            _sprite.Texture = direction.X != 0.0f ? _downDiagonal : _down;
        }
        else if (direction.Y < 0.0f)
        {
            _sprite.Texture = direction.X != 0.0f ? _upDiagonal : _up;
        }
        else
        {
            _sprite.Texture = _side;
        }
    }
}