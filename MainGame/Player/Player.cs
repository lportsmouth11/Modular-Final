using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float MoveSpeed = 300f;
    private float MovementDirection;
    [Export] PackedScene BulletScene;

    public override void _Ready()
    {
        InputReader inputReader = GetNode<InputReader>("/root/InputReader");

        inputReader.MoveInput += OnMoveInput;
        inputReader.PlayerShoot += OnShoot;
    }

    private void OnMoveInput(float direction)
    {
        MovementDirection = direction;
    }

    private void OnShoot()
    {
        Bullet bullet = BulletScene.Instantiate<Bullet>();

        GetTree().CurrentScene.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity = new Vector2(MovementDirection * MoveSpeed, 0);

        MoveAndSlide();
    }

    public override void _ExitTree()
    {
        InputReader inputReader = GetNode<InputReader>("/root/InputReader");

        if (inputReader != null)
        {
            inputReader.MoveInput -= OnMoveInput;
            inputReader.PlayerShoot -= OnShoot;
        }
    }

}
