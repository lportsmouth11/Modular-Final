using Godot;
using System;

public partial class GameManager : Node
{
    [Export] public int CurrentScore {get; private set;} = 0;
    [Export] public int CurrentMoney {get; private set;} = 0;
    private bool HasEnded = false;
    private GameManager gameManager;
    SaveManager saveManager;

    public override void _Ready()
    {
        saveManager = GetNode<SaveManager>("/root/SaveManager");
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
        currency = currency * (int)(saveManager.Data.CashMultiplier);
        score = score * (int)(saveManager.Data.ScoreMultiplier);
        CurrentScore += score;
        CurrentMoney += currency;

        GameEvents.OnCurrencyChanged(CurrentMoney);
        GameEvents.OnScoreChanged(CurrentScore);

        GD.Print($"Current score: {CurrentScore}");
        GD.Print($"Current cash: {CurrentMoney}");
    }

    private void EndRun()
    {
        if (HasEnded)
            return;

        HasEnded = true;

        GetTree().CallDeferred(
            SceneTree.MethodName.ChangeSceneToFile,
            "res://MainGame/Scenes/GameOver/game_over.tscn"
        );
    }


}
