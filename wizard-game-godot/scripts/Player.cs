
using Godot;

// Handles player movement and physics.
public partial class Player : CharacterBody2D
{
    [Export] public float MoveSpeed = 200.0f;
    [Export] public float JumpForce = 400.0f;
    [Export] public float Gravity = 980.0f;
    [Export] public float Acceleration = 1500.0f; 
    [Export] public float Deceleration = 2000.0f; 
    [Export] public float CrouchSpeed = 80.0f;
    [Export] public Vector2 StandingSize = new Vector2(20.0f, 24.0f);  // Width, height while standing.
    [Export] public Vector2 CrouchingSize = new Vector2(20.0f, 12.0f); // Width, height while crouching.
    [Export] public float CoyoteTime = 0.1f; // Time allowed to jump after leaving the ground (seconds).
    [Export] public float JumpBufferTime = 0.1f; // Time allowed to jump after pressing the jump button (seconds).
    [Export] public float DropThroughTime = 0.2f; // How long the player ignores drop-through platforms (seconds).
    [Export] public float DoubleTapTime = 0.25f; // Max time between two crouch taps to drop (seconds).
    [Export] public float FastFallMultiplier = 2.0f; // Gravity multiplier while holding crouch in the air.
    [Export] public float MaxFallSpeed = 500.0f; // Max falling speed normally (pixels/second).
    [Export] public float FastFallMaxSpeed = 800.0f; // Max falling speed while holding crouch (pixels/second).
    [Export] public float JumpCutMultiplier = 0.5f; // Fraction of upward speed kept when jump is released early.
    [Export] public int MaxHealth = 3;
    [Export] public float InvincibilityTime = 1.0f; // Seconds of i-frames after being hit.
    [Export] public PackedScene SpellScene = null!; // The spell to cast (drag spell.tscn here).
    [Export] public float AttackCooldown = 0.3f; // Minimum time between casts (seconds).
    private bool _isCrouching = false;
    private CollisionShape2D _collision = null!;
    private CollisionShape2D _hurtboxCollision = null!;    
    private RectangleShape2D _standingShape = null!;
    private RectangleShape2D _crouchingShape = null!;
    private float _coyoteTimer = 0.0f;
    private float _jumpBufferTimer = 0.0f;
    private float _dropTimer = 0.0f;
    private float _doubleTapTimer = 0.0f;

    // Read-only states for rendering and other game systems.
    public bool IsCrouching => _isCrouching;
    public bool IsGrounded => IsOnFloor();
    public bool IsMoving => Mathf.Abs(Velocity.X) > 0.1f;
    public bool IsJumping => !IsOnFloor() && Velocity.Y < 0;
    public bool IsFalling => !IsOnFloor() && Velocity.Y > 0;

    private float _facing = 1.0f;     // 1 = facing right, -1 = facing left. Spells fly this way.
    private float _attackTimer = 0.0f;
    private Label _healthLabel = null!;


    // Initializes the player's collision shapes.
    public override void _Ready()
    {
        _collision = GetNode<CollisionShape2D>("CollisionShape2D");

        _standingShape = new RectangleShape2D
        {
            Size = StandingSize
        };

        _crouchingShape = new RectangleShape2D
        {
            Size = CrouchingSize
        };

        _collision.Shape = _standingShape;

        _hurtboxCollision = GetNode<CollisionShape2D>("Hurtbox/CollisionShape2D");
        _hurtboxCollision.Shape = _standingShape;

        Health health = GetNode<Health>("Health");
        health.Setup(MaxHealth);
        health.HealthChanged += OnHealthChanged;
        health.Died += OnDied;

        GetNode<Hurtbox>("Hurtbox").InvincibilityTime = InvincibilityTime;

        _healthLabel = GetNode<Label>("HUD/HealthLabel");
        OnHealthChanged(health.CurrentHealth, health.MaxHealth);
    }

    // Updates player movement every physics tick.
    // delta: Time since the previous physics tick (seconds).
    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Apply gravity when airborne, stronger while holding crouch (fast fall).
        if (!IsOnFloor())
        {
            bool fastFalling = Input.IsActionPressed("crouch");

            float gravity = fastFalling ? Gravity * FastFallMultiplier : Gravity;
            float maxFallSpeed = fastFalling ? FastFallMaxSpeed : MaxFallSpeed;

            velocity.Y += gravity * (float)delta; // v = u + at

            // Limit how fast the player can fall.
            velocity.Y = Mathf.Min(velocity.Y, maxFallSpeed);

            // Variable jump height: releasing jump while rising cuts the jump short.
            if (Input.IsActionJustReleased("jump") && velocity.Y < 0.0f)
            {
                velocity.Y *= JumpCutMultiplier;
            }
        }

        UpdateCrouch();

        UpdateJump(ref velocity, (float)delta);

        UpdateDropThrough((float)delta);

        // Horizontal input: -1 (left), 0 (idle), 1 (right).
        float direction = Input.GetAxis("move_left", "move_right");

        if (direction != 0.0f)
        {
            _facing = direction > 0.0f ? 1.0f : -1.0f;
        }

        float speed = _isCrouching ? CrouchSpeed : MoveSpeed;

        // Calculate the desired horizontal velocity.
        float targetVelocity = direction * speed;

        // Use acceleration when moving and deceleration when no horizontal input is provided.
        float rate = direction != 0.0f ? Acceleration : Deceleration;

        // move currrent velocity towards the target velocity at the specified rate (Acceleration or Deceleration)
        velocity.X = Mathf.MoveToward(velocity.X, targetVelocity, rate * (float)delta);

        // Apply movement and resolve collisions.
        Velocity = velocity;
        MoveAndSlide();
        UpdateAttack((float)delta);

        
    }

    // Handles normal jumping, coyote time and jump buffering.
    // velocity: Player velocity passed by reference so changes persist.
    // delta: Time since the previous physics tick (seconds).
    private void UpdateJump(ref Vector2 velocity, float delta)
    {
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
        }
        else
        {
            // Count down while airborne, clamping at zero.
            _coyoteTimer = Mathf.Max(0.0f, _coyoteTimer - delta);
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            // Expire the buffered input after the configured duration.
            _jumpBufferTimer = Mathf.Max(0.0f, _jumpBufferTimer - delta);
        }

        bool canJump = IsOnFloor() || _coyoteTimer > 0.0f;

        if (_jumpBufferTimer > 0.0f && canJump && !_isCrouching)
        {
            velocity.Y = -JumpForce;

            // Reset timers
            _coyoteTimer = 0.0f;
            _jumpBufferTimer = 0.0f;
        }
    }

    // Lets the player drop through one-way platforms by jumping while crouched.
    // delta: Time since the previous physics tick (seconds).
    private void UpdateDropThrough(float delta)
    {
        // Shrink the double-tap window, clamping at zero.
        _doubleTapTimer = Mathf.Max(0.0f, _doubleTapTimer - delta);

        bool doubleTapped = false;

        if (Input.IsActionJustPressed("crouch"))
        {
            if (_doubleTapTimer > 0.0f)
            {
                doubleTapped = true;

                // Close the window so a third tap starts fresh.
                _doubleTapTimer = 0.0f;
            }
            else
            {
                // First tap: open the window.
                _doubleTapTimer = DoubleTapTime;
            }
        }

        if (doubleTapped && IsOnFloor())
        {
            // Stop colliding with drop-through platforms.
            SetCollisionMaskValue(PlatformLayer, false);
            _dropTimer = DropThroughTime;

            // Cancel the buffered jump and coyote time,
            // otherwise the player can jump straight back up.
            _jumpBufferTimer = 0.0f;
            _coyoteTimer = 0.0f;
        }
        else if (_dropTimer > 0.0f)
        {
            // Count down, clamping at zero (same pattern as the coyote timer).
            _dropTimer = Mathf.Max(0.0f, _dropTimer - delta);

            if (_dropTimer == 0.0f)
            {
                // Time's up: collide with platforms again.
                SetCollisionMaskValue(PlatformLayer, true);
            }
        }
    }

    private const int PlatformLayer = 2; // Physics layer used by drop-through platforms.

    // Handles transitions between standing and crouching.
    private void UpdateCrouch()
    {
        bool wantsToCrouch = Input.IsActionPressed("crouch");

        if (wantsToCrouch && IsOnFloor() && !_isCrouching)
        {
            SetCrouching(true);
        }
        else if (!wantsToCrouch && _isCrouching && CanStand())
        {
            SetCrouching(false);
        }
    }

    // Switches the body and hurtbox between their standing and crouching shapes.
    private void SetCrouching(bool crouching)
    {
        _isCrouching = crouching;

        RectangleShape2D shape = crouching ? _crouchingShape : _standingShape;

        // Keep the bottom of the shapes fixed when crouching.
        Vector2 offset = crouching ? new Vector2(0, (StandingSize.Y - CrouchingSize.Y) / 2.0f) : Vector2.Zero;

        _collision.Shape = shape;
        _collision.Position = offset;

        _hurtboxCollision.Shape = shape;
        _hurtboxCollision.Position = offset;
    }

    
    // Checks whether the player can safely transition
    // from crouching to standing.
    // Returns: true if the standing collision shape is unobstructed.
    private bool CanStand()
    {
        // Configure a hypothetical collision check using
        // the player's full-sized standing collision shape.
        PhysicsShapeQueryParameters2D query = new PhysicsShapeQueryParameters2D
        {
            Shape = _standingShape,

            // Place the hypothetical shape at the player's
            // current position, rotation and scale in the world.
            Transform = GlobalTransform,

            // Only check physics layers that the player
            // is configured to collide with.
            CollisionMask = this.CollisionMask,

            // Exclude the player's own physics body so that
            // we don't detect a collision with ourselves.
            Exclude = new Godot.Collections.Array<Rid>
            {
                GetRid()
            }
        };

        // Access the current world's 2D physics space,
        // which contains its registered collision objects.
        PhysicsDirectSpaceState2D space = GetWorld2D().DirectSpaceState;

        // Execute the collision query.
        // Limit the results to one since any overlap
        // is enough to prevent the player from standing.
        Godot.Collections.Array<Godot.Collections.Dictionary> collisions =
            space.IntersectShape(query, 1);

        // Standing is safe only if no collisions were detected.
        return collisions.Count == 0;
    }

// Casts a spell when attack is pressed and the cooldown has finished.
private void UpdateAttack(float delta)
{
    _attackTimer = Mathf.Max(0.0f, _attackTimer - delta);

    if (Input.IsActionJustPressed("attack") && _attackTimer == 0.0f)
    {
        CastSpell();
        _attackTimer = AttackCooldown;
    }
}

// Creates a spell and sends it the way the player is facing.
private void CastSpell()
{
    Spell spell = SpellScene.Instantiate<Spell>();
    spell.Direction = new Vector2(_facing, 0.0f);

    // Add it to the level, not the player, so it doesn't move with the player.
    GetParent().AddChild(spell);

    // Start just in front of the player, lower down when crouching.
    float heightOffset = _isCrouching ? (StandingSize.Y - CrouchingSize.Y) / 2.0f : 0.0f;
    spell.GlobalPosition = GlobalPosition + new Vector2(_facing * 12.0f, heightOffset);
}

private void OnHealthChanged(int current, int max)
{
    _healthLabel.Text = $"Health: {current}/{max}";
}

// Remove the player when it dies (for now).
private void OnDied()
{
    QueueFree();
}

}
