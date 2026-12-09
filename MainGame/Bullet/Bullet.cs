using Godot;
using System;

public partial class Bullet : Area2D
{
    [Export] public float Speed = 500f;
    [Export] public int Damage = 1;

    public override void _Ready()
    {
        AreaEntered += OnAreaEntered;
    }

    public override void _Process(double delta)
    {
        Position += Vector2.Up * Speed * (float)delta;

        if (Position.Y < 0)
        {
            QueueFree();
        }
    }

    private void OnAreaEntered(Area2D area)
    {
        GD.Print("Bullet collided with: ", area.Name);

        if (area is Enemy enemy)
        {
            GD.Print("Enemy detected! Applying damage.");

            enemy.TakeDamage(Damage);
            QueueFree();
        }
    }

}
