using Godot;
using System;

public partial class GameManager : Node
{
    [Export] public int CurrentScore {get; private set;} = 0;
    [Export] public int CurrentMoney {get; private set;} = 0;

    private bool GameOver = false;
    private GameManager gameManager;

    public override void _Ready()
    {
        GameEvents.EnemyDestroyed += OnEnemyDestroyed;
        GameEvents.PlayerDied += EndRun;
    }

    public override void _ExitTree()
    {
        GameEvents.EnemyDestroyed -= OnEnemyDestroyed;
        GameEvents.PlayerDied -= EndRun;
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

    private void EndRun()
    {
        if (GameOver)
        {
            return;
        }

        GameOver = true;

        GetTree().ChangeSceneToFile("res://MainGame/Scenes/GameOver/game_over.tscn");
    }


}
