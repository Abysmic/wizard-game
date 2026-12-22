using Godot;

// An area that can be hit. Passes damage on to the "Health" node next to it.
public partial class Hurtbox : Area2D
{
    // Seconds to ignore hits after being hit (i-frames). Set by the owner.
    public float InvincibilityTime { get; set; }

    private Health _health = null!;
    private float _invincibleTimer = 0.0f;

    public override void _Ready()
    {
        _health = GetParent().GetNode<Health>("Health");
    }

    public override void _PhysicsProcess(double delta)
    {
        _invincibleTimer = Mathf.Max(0.0f, _invincibleTimer - (float)delta);
    }

    // Called by whatever hit this hurtbox.
    public void ReceiveHit(int damage)
    {
        if (_invincibleTimer > 0.0f)
        {
            return;
        }

        _health.TakeDamage(damage);
        _invincibleTimer = InvincibilityTime;
    }
}