using Godot;
using System;

public static class GameEvents
{
    public static event Action<int, int> EnemyDestroyed;

    public static void OnEnemyDestroyed(int currency, int score)
    {
        EnemyDestroyed?.Invoke(currency, score);
    }
}
