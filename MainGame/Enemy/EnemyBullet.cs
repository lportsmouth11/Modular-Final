using Godot;
using System;

public partial class EnemyBullet : Area2D
{
    [Export] public float MoveSpeed = 600f;
    [Export] public int Damage = 1;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        Position += Vector2.Down * MoveSpeed * (float)delta;

        if (GlobalPosition.Y > GetViewportRect().Size.Y + 50)
        {
            QueueFree();
        }
    }

    private async void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            await player.TakeDamage(Damage);
            GD.Print($"Collided with: {body}");
            QueueFree();
        }
    }
}
