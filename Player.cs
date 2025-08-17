using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] float SPEED = 300f;
    [Export] float GRAVITY = 5000f;
    [Export] float ACCELERATION = 1200f;
    [Export] float FRICTION = 1400f;

    Sprite2D body_sprite;
    Line2D VelocityVectorLine;

    public override void _Ready()
    {
        base._Ready();
        body_sprite = GetNode<Sprite2D>("BodySprite");
        VelocityVectorLine = GetNode<Line2D>("VelocityLine2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        var input_vector = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        var new_velocity = new Vector2(0, 0);

        if (input_vector.X != 0)
        {
            new_velocity.X = Mathf.MoveToward(this.Velocity.X, input_vector.X * SPEED, (float)delta * ACCELERATION);
            this.Velocity = new_velocity;
        }
        else
        {
            new_velocity.X = Mathf.MoveToward(this.Velocity.X, 0, (float)delta * FRICTION);
            this.Velocity = new_velocity;
        }

        if (!IsOnFloor())
        {
            new_velocity.Y += GRAVITY * (float)delta;
            this.Velocity = new_velocity;
        }

        VelocityVectorLine.SetPointPosition(1, this.Velocity);

        body_sprite.LookAt(VelocityVectorLine.GetPointPosition(1));


        MoveAndSlide();

    }

}
