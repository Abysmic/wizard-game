using Godot;

// The owner (Player, Enemy, ...) must call Setup() with its max health.
public partial class Health : Node
{
    [Signal] public delegate void HealthChangedEventHandler(int current, int max);
    [Signal] public delegate void DiedEventHandler();

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }

    // Sets the max health and fills health to full.
    public void Setup(int maxHealth)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
    }

    // Reduces health and announces the change. currently death does nothing, but will add a trigger in the future
    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);

        if (CurrentHealth == 0)
        {
            EmitSignal(SignalName.Died);
        }
    }
}
