using Godot;
using System;

public class SaveData
{
    public int HighScore {get; set;} = 0;
    public int TotalEnemiesDefeated {get; set;} = 0;
    public int TotalCashEarned {get; set;} = 0;
    public float ScoreMultiplier {get; set;} = 1.0f;
    public float CashMultiplier {get; set;} = 1.0f;
    public float ScoreUpgradeCost {get; set;} = 10;
    public float CashUpgradeCost {get; set;} = 10;
}
