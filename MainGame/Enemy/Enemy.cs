using Godot;
using System;
using System.Text.RegularExpressions;

public partial class Enemy : Area2D
{
    [Export] int Health = 3;
    [Export] int CurrencyReward = 10;
    [Export] int ScoreReward = 100;

    public event Action Died;

    public void TakeDamage(int damage)
    {
        Health -= damage;
        ChangeColour();

        if (Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GameEvents.OnEnemyDestroyed(CurrencyReward, ScoreReward);
        ChangeColour();

        Died?.Invoke();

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
