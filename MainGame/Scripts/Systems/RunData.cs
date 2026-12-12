using Godot;
using System;

public partial class RunData : Node
{
    public int FinalScore {get; set;}
    public int FinalCash {get; set;}
    public int FinalWave {get; set;} = 1;
    public int Cash = 0;
    SaveManager saveManager;
    public override void _Ready()
    {
        saveManager = GetNode<SaveManager>("/root/SaveManager");
        GameEvents.EnemyDestroyed += OnEnemyDestroyed;
        GameEvents.WaveChanged += OnWaveChanged;

        GD.Print($"RunData current wave: {FinalWave}"); 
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

    public bool CheckHighestWave()
    {
        if (FinalWave > saveManager.Data.HighestWave)
        {
            saveManager.Data.HighestWave = FinalWave;
            saveManager.SaveGame();
            return true;
        }

        return false;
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

    private void OnWaveChanged(int wave)
    {
        FinalWave = wave;
    }


    public void ResetRun()
    {
        FinalScore = 0;
        FinalCash = 0;
        FinalWave = 1;
    }
}
