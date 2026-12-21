using Godot;

public partial class MapPlayer : CharacterBody2D
{
    [Export] public float Speed = 220.0f;

    private Sprite2D _sprite;
    private Texture2D _down;
    private Texture2D _downDiagonal;
    private Texture2D _side;
    private Texture2D _upDiagonal;
    private Texture2D _up;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _down = GD.Load<Texture2D>("res://assets/sprites/wizard_1.png");
        _downDiagonal = GD.Load<Texture2D>("res://assets/sprites/wizard_2.png");
        _side = GD.Load<Texture2D>("res://assets/sprites/wizard_3.png");
        _upDiagonal = GD.Load<Texture2D>("res://assets/sprites/wizard_4.png");
        _up = GD.Load<Texture2D>("res://assets/sprites/wizard_5.png");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            "ui_left",
            "ui_right",
            "ui_up",
            "ui_down"
        );

        Velocity = direction * Speed;
        MoveAndSlide();

        if (direction == Vector2.Zero)
        {
            return;
        }

        bool isLeft = direction.X < 0.0f;
        _sprite.FlipH = isLeft;

        if (direction.Y > 0.0f)
        {
            _sprite.Texture = direction.X != 0.0f
                ? _downDiagonal
                : _down;
        }
        else if (direction.Y < 0.0f)
        {
            _sprite.Texture = direction.X != 0.0f
                ? _upDiagonal
                : _up;
        }
        else
        {
            _sprite.Texture = _side;
        }
    }
}
