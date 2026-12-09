using Godot;
using System;

public static class GameEvents
{
    public static event Action<int, int> EnemyDestroyed;
    public static event Action<int> CurrencyChanged;
    public static event Action<int> ScoreChanged;
    public static event Action PlayerDied;

    public static void OnEnemyDestroyed(int currency, int score)
    {
        EnemyDestroyed?.Invoke(currency, score);
    }

    public static void OnCurrencyChanged(int currency)
    {
        CurrencyChanged?.Invoke(currency);
    }

    public static void OnScoreChanged(int score)
    {
        ScoreChanged?.Invoke(score);
    }

    public static void OnPlayerDied()
    {
        PlayerDied?.Invoke();
    }
}
