using Godot;
using System;
using System.Transactions;

public partial class Player : PlatformerCharacter2D
{

    [Signal]
    public delegate void DeathAnimEndsEventHandler();

    [Export] TileMapLayer HazardLayer;

    [Export]
    AnimatedSprite2D animSprite { get; set; }

    KinematicCollision2D collision;

	CollisionShape2D circleCol;
	Area2D area;


    public const float Speed = 100.0f;
	public const float JumpVelocity = -200.0f;


	public Vector2 velocity;
    public override void _Ready()
    {
        circleCol = GetNode<CollisionShape2D>("CircleCol");
        area = GetNode<Area2D>("Area2D");
    }

    public void _on_anim_sprite_animation_finished()
	{
		//EmitSignal
	}

    public override void _PhysicsProcess(double delta)
	{

        collision = MoveAndCollide(Velocity * (float)delta, false, 0.01f);

        if (collision != null)
        {
            GD.Print(collision.GetColliderId());
            if (collision.GetColliderId() == 35165046033 && isAlive == true)
            {
                isAlive = false;
            }
        }

        
        //AnimController
        if ((Velocity.X != 0) && (isAlive == true))
        {
            animSprite.Play("run");
        }
        else if (isAlive == false && animSprite.IsPlaying() == true)
        {
            animSprite.Play("dead");
        }
        else if (isAlive == true) animSprite.Play("idle");


        if (animSprite.IsPlaying() == false && isAlive == false)
        {
            EmitSignal(SignalName.DeathAnimEnds);
            
        }


        // Add the gravity.
        if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
        }
        else
        {
            velocity.Y = 0;
        }

        // Handle Jump.
        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor() && isAlive)
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero & isAlive == true)
		{
			velocity.X = direction.X * Speed;
		}
		else 
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
