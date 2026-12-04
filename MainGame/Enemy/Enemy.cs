using Godot;
using System;

public partial class Enemy : Area2D
{
    [Export] int Health = 3;
    [Export] int CurrencyReward = 10;
    [Export] int ScoreReward = 100;

    public event Action Died;

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GameEvents.OnEnemyDestroyed(CurrencyReward, ScoreReward);

        Died?.Invoke();

        QueueFree();
    }
}
