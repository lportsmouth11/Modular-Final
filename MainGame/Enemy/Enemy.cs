using Godot;
using System;
using System.Text.RegularExpressions;

public partial class Enemy : Area2D
{
    [Export] public PackedScene EnemyBullet;
    [Export] public int Health = 3;
    [Export] int CurrencyReward = 10;
    [Export] int ScoreReward = 100;
    public event Action<Enemy> Died;

    private bool IsDead = false;

    public void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }

        Health -= damage;
        ChangeColour();

        if (Health <= 0)
        {
            Die();
        }
    }

    public void Shoot()
    {
        EnemyBullet bullet = EnemyBullet.Instantiate<EnemyBullet>();

        GetTree().CurrentScene.AddChild(bullet);

        bullet.GlobalPosition = GlobalPosition - new Vector2(15, 5);
        bullet.GlobalRotation = 180;
    }

    private void Die()
    {
        GD.Print("Enemy died!");
        if (IsDead)
        {
            return;
        }

        IsDead = true;

        GameEvents.OnEnemyDestroyed(CurrencyReward, ScoreReward);
        ChangeColour();

        Died?.Invoke(this);

        QueueFree();
    }

    private void ChangeColour()
    {
        var poly2D = GetNode<Polygon2D>("Polygon2D");
        var DefaultColor = poly2D.Color;

        if (poly2D != null)
        {
            switch (Health)
            {
                case 3:
                DefaultColor = poly2D.Color;
                    break;
                
                case 2:
                    poly2D.Color = Colors.Orange;
                    break;
                
                case 1:
                    poly2D.Color = Colors.Red;
                    break;
            }
        }
    }
}
