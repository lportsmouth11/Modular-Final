using Godot;
using System;

public partial class RunData : Node
{
    public int FinalScore {get; set;}
    public int FinalCash {get; set;}
    public int Cash = 0;
    SaveManager saveManager;
    SaveData Data;
    public override void _Ready()
    {
        saveManager = GetNode<SaveManager>("/root/SaveManager");
        GameEvents.EnemyDestroyed += OnEnemyDestroyed;
    }

    public override void _ExitTree()
    {
        GameEvents.EnemyDestroyed -= OnEnemyDestroyed;
    }

    public bool CheckHighScore()
    {
        if (FinalScore > saveManager.Data.HighScore)
        {
            saveManager.Data.HighScore = FinalScore;
            saveManager.SaveGame();
            return true;
        }

        return false;
    }

    public void AddCash(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Cash += amount;
        GameEvents.OnCurrencyChanged(Cash);
    }

    public bool AttemptTransaction(int cost)
    {
        if (Cash >= cost)
        {
            return true;
        }
        
        return false;
    }


    private void OnEnemyDestroyed(int currency, int score)
    {
        FinalScore += score;
        FinalCash += currency;
        Cash += currency;
    }


    public void ResetRun()
    {
        FinalScore = 0;
        FinalCash = 0;
    }
}
