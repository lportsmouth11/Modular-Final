using Godot;
using System;

public static class GameEvents
{
    public static event Action<int, int> EnemyDestroyed;
    public static event Action<int> CurrencyChanged;
    public static event Action<int> ScoreChanged;
    public static event Action<int> WaveChanged;
    public static event Action PlayerDied;
    public static event Action PlayerShot;
    public static event Action PlayerDamaged;
    public static event Action ButtonClicked;
    public static event Action<int, int, int> UpdateUI;
    public static event Action<int, int, int, int, float, float> UpdateStatsPanel;
    public static event Action ResetData;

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

    public static void OnWaveChanged(int wave)
    {
        WaveChanged?.Invoke(wave);
        GD.Print("Event Fired");
    }

    public static void OnPlayerDied()
    {
        PlayerDied?.Invoke();
    }

    public static void OnPlayerShot()
    {
        PlayerShot?.Invoke();
    }

    public static void OnPlayerDamaged()
    {
        PlayerDamaged?.Invoke();
    }

    public static void OnButtonClicked()
    {
        ButtonClicked?.Invoke();
    }

    public static void OnUpdateUI(int _number1, int _number2, int _number3)
    {
        UpdateUI?.Invoke(_number1, _number2, _number3);
    }

    public static void OnUpdateStatsPanel(int score, int wave, int defeatedEnemies, int cash, float scoreMulti, float cashMulti)
    {
        UpdateStatsPanel?.Invoke(score, wave, defeatedEnemies, cash, scoreMulti, cashMulti);
    }

    public static void OnResetData()
    {
        ResetData?.Invoke();
    }
}
