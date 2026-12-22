using Godot;

// A magic projectile that flies in a straight line and damages the first thing it hits.
public partial class Spell : Area2D
{
    [Export] public float Speed = 300.0f;
    [Export] public int Damage = 1;
    [Export] public float Lifetime = 10f; // Seconds before the spell fizzles out.

    public Vector2 Direction = Vector2.Right;

    private float _timeLeft = 0.0f;

    public override void _Ready()
    {
        _timeLeft = Lifetime;
        AreaEntered += OnAreaEntered;
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * Speed * (float)delta;

        _timeLeft -= (float)delta;
        if (_timeLeft <= 0.0f)
        {
            QueueFree();
        }
    }

    // Hit something that can take damage.
    private void OnAreaEntered(Area2D area)
    {
        if (area is Hurtbox hurtbox)
        {
            hurtbox.ReceiveHit(Damage);
            QueueFree();
        }
    }

    // Hit something solid, like the floor or a wall.
    private void OnBodyEntered(Node2D body)
    {
        QueueFree();
    }
}