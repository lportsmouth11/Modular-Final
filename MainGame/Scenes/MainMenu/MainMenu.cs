using Godot;
using System;

public partial class MainMenu : Control
{
    [Export] private Button PlayButton;
    [Export] private Button QuitButton;
    [Export] private Button ResetData;

    [Export] private Label HighestScore;
    [Export] private Label HighestWave;
    [Export] private Label DefeatedEnemies;
    [Export] private Label TotalCash;
    [Export] private Label ScoreMultiplier;
    [Export] private Label CashMultiplier;
    SaveManager saveManager;

    public override void _Ready()
    {
        PlayButton.Pressed += OnPlayPressed;
        QuitButton.Pressed += OnQuitPressed;
        ResetData.Pressed += OnResetDataClicked;

        saveManager = GetNode<SaveManager>("/root/SaveManager");

        GameEvents.UpdateStatsPanel += OnUpdateStatsPanel;
        GameEvents.OnUpdateStatsPanel(saveManager.Data.HighScore, saveManager.Data.HighestWave, saveManager.Data.TotalEnemiesDefeated, saveManager.Data.TotalCashEarned, 
            saveManager.Data.ScoreMultiplier, saveManager.Data.CashMultiplier);
    }

    public override void _ExitTree()
    {
        GameEvents.UpdateStatsPanel -= OnUpdateStatsPanel;
    }

    private void OnUpdateStatsPanel(int score, int wave, int defeatedEnemies, int cash, float scoreMulti, float cashMulti)
    {
        HighestScore.Text = $"Highest Score: {score}";
        HighestWave.Text = $"Highest Wave: {wave}";
        DefeatedEnemies.Text = $"Total Enemies Defeated: {defeatedEnemies}";
        TotalCash.Text = $"Total Cash Earned: ${cash}";
        ScoreMultiplier.Text = $"Score Multiplier: {scoreMulti:F2}"; // F2 forces the ui to round to 2 decimal places
        CashMultiplier.Text = $"Cash Multiplier: {cashMulti:F2}";
        GD.Print(CashMultiplier.Text);
    }


    private void OnPlayPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().ChangeSceneToFile(
            "res://MainGame/Scenes/PlayScene/play_scene.tscn"
        );
    }

    private void OnQuitPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().Quit();
    }

    private void OnResetDataClicked()
    {
        GameEvents.OnResetData();
    }

}
