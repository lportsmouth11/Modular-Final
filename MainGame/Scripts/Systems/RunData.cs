using Godot;
using System;

public partial class RunData : Node
{
    public int FinalScore {get; set;}
    public int FinalCash {get; set;}
    public int Cash = 0;
    public override void _Ready()
    {
        GameEvents.EnemyDestroyed += OnEnemyDestroyed;
    }

    public override void _ExitTree()
    {
        GameEvents.EnemyDestroyed -= OnEnemyDestroyed;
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


    private void OnEnemyDestroyed(int currency, int score)
    {
        FinalScore += score;
        FinalCash += currency;
    }


    public void ResetRun()
    {
        FinalScore = 0;
        FinalCash = 0;
    }
}
