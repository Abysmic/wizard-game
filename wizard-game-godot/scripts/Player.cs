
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
    [Export] public float StandingRadius = 12.0f;
    [Export] public float CrouchingRadius = 6.0f;

    private bool _isCrouching = false;
    private CollisionShape2D _collision = null!;    
    private CircleShape2D _standingShape = null!;
    private CircleShape2D _crouchingShape = null!;

    // Read-only states for rendering and other game systems.
    public bool IsCrouching => _isCrouching;
    public bool IsGrounded => IsOnFloor();
    public bool IsMoving => Mathf.Abs(Velocity.X) > 0.1f;
    public bool IsJumping => !IsOnFloor() && Velocity.Y < 0;
    public bool IsFalling => !IsOnFloor() && Velocity.Y > 0;

    // Initializes the player's collision shapes.
    public override void _Ready()
    {
        _collision = GetNode<CollisionShape2D>("CollisionShape2D");

        _standingShape = new CircleShape2D
        {
            Radius = StandingRadius
        };

        _crouchingShape = new CircleShape2D
        {
            Radius = CrouchingRadius
        };

        _collision.Shape = _standingShape;
    }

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

        UpdateCrouch();

        // Allow jumping only when grounded and not crouching.
        if (Input.IsActionJustPressed("jump") && IsOnFloor() && !_isCrouching)
        {
            velocity.Y = -JumpForce;
        }

        // Horizontal input: -1 (left), 0 (idle), 1 (right).
        float direction = Input.GetAxis("move_left", "move_right");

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
    }

    // Handles transitions between standing and crouching.
    private void UpdateCrouch()
    {
        bool wantsToCrouch = Input.IsActionPressed("crouch");

        if (wantsToCrouch && IsOnFloor() && !_isCrouching)
        {
            _isCrouching = true;
            _collision.Shape = _crouchingShape;

            // Keep the bottom of the collision shape fixed.
            _collision.Position = new Vector2(0, StandingRadius - CrouchingRadius);
        }
        else if (!wantsToCrouch && _isCrouching && CanStand())
        {
            _isCrouching = false;
            _collision.Shape = _standingShape;
            _collision.Position = Vector2.Zero;
        }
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
}
