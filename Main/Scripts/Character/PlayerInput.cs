using Godot;
using System;

public partial class PlayerInput : CharacterBody2D
{
    public float _speed = 100.0f;
    private float _jumpSpeed = -400.0f;
    public float Gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    // public void GetInput()
    // {
    //     float movementInput = Input.GetAxis("Left", "Right");
    //     Velocity = movementInput * _speed;
    // }
    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        velocity.Y += Gravity * (float)delta;

        // Handle jump.
        if (Input.IsActionJustPressed("Jump") && IsOnFloor())
            velocity.Y = _jumpSpeed;

        float movementInput = Input.GetAxis("Left", "Right");
        velocity.X = movementInput * _speed;

        Velocity = velocity;

        // GetInput();
        MoveAndSlide();

    }

}
