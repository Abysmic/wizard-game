using Godot;

// An area that damages any Hurtbox it overlaps.
public partial class Hitbox : Area2D
{   
    public int Damage { get; set; }

    public override void _PhysicsProcess(double delta)
    {
        foreach (Area2D area in GetOverlappingAreas())
        {
            if (area is Hurtbox hurtbox)
            {
                hurtbox.ReceiveHit(Damage);
            }
        }
    }
}
