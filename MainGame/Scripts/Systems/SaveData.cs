using Godot;
using System;

public class SaveData
{
    public int HighScore {get; set;} = 0;
    public int HighestWave {get; set;} = 1;
    public int TotalEnemiesDefeated {get; set;} = 0;
    public int TotalCashEarned {get; set;} = 0;
    public float ScoreMultiplier {get; set;} = 1.0f;
    public float CashMultiplier {get; set;} = 1.0f;
    public int ScoreUpgradeCost {get; set;} = 10;
    public int CashUpgradeCost {get; set;} = 10;

    public void ResetValues()
    {
        HighScore = 0;
        HighestWave = 1;
        TotalEnemiesDefeated = 0;
        TotalCashEarned = 0;
        ScoreMultiplier = 1.0f;
        CashMultiplier = 1.0f;
        ScoreUpgradeCost = 10;
        CashUpgradeCost = 10;
    }
}
