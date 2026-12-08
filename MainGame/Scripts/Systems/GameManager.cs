using Godot;
using System;

public partial class GameManager : Node
{
    [Export] public int CurrentScore {get; private set;} = 0;
    [Export] public int CurrentMoney {get; private set;} = 0;
    private GameManager gameManager;

    public override void _Ready()
    {
        GameEvents.EnemyDestroyed += OnEnemyDestroyed; 
    }

    public override void _ExitTree()
    {
        GameEvents.EnemyDestroyed -= OnEnemyDestroyed;
    }

    private void OnEnemyDestroyed(int currency, int score)
    {
        CurrentScore += score;
        CurrentMoney += currency;

        GameEvents.OnCurrencyChanged(CurrentMoney);
        GameEvents.OnScoreChanged(CurrentScore);

        GD.Print($"Current score: {CurrentScore}");
        GD.Print($"Current cash: {CurrentMoney}");
    }


}
