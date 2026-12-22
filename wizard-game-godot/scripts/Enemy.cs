using Godot;

// A test enemy with no AI: it stands still, hurts the player on contact and can be destroyed.
public partial class Enemy : CharacterBody2D
{
    [Export] public int MaxHealth = 3;
    [Export] public float InvincibilityTime = 0.0f;
    [Export] public int ContactDamage = 1;

    public override void _Ready()
    {
        Health health = GetNode<Health>("Health");
        health.Setup(MaxHealth);
        health.HealthChanged += OnHealthChanged;
        health.Died += OnDied;

        GetNode<Hurtbox>("Hurtbox").InvincibilityTime = InvincibilityTime;
        GetNode<Hitbox>("Hitbox").Damage = ContactDamage;
    }

    private void OnHealthChanged(int current, int max)
    {
        GD.Print($"{Name} health: {current}/{max}");
    }

    private void OnDied()
    {
        QueueFree();
    }
}
