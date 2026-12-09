using Godot;
using System;

public partial class Shop : Control
{
    [Export] private Label CashLabel;
    [Export] private Button CashUpgradeButton;
    [Export] private Button ScoreUpgradeButton;
    [Export] private Button MainMenu;
    [Export] private Button NewRun;

    RunData runData;
    SaveManager saveManager;

    public override void _Ready()
    {
        runData = GetNode<RunData>("/root/RunData");
        saveManager = GetNode<SaveManager>("/root/SaveManager");
        UpdateUI();

        CashUpgradeButton.Pressed += OnCashUpgradePressed;
        ScoreUpgradeButton.Pressed += OnScoreUpgradePressed;

        MainMenu.Pressed += OnMainMenuPressed;
        NewRun.Pressed += OnNewRunPressed;

    }
    
    private void UpdateUI()
    {
        CashLabel.Text = $"${runData.Cash}";

        CashUpgradeButton.Text = $"Upgrade Cash Rewards: Cost {saveManager.Data.CashUpgradeCost}";
        ScoreUpgradeButton.Text = $"Upgrade Score Rewards: Cost {saveManager.Data.ScoreUpgradeCost}";

        if (runData.Cash < saveManager.Data.CashUpgradeCost)
        {
            CashUpgradeButton.Disabled = true;
        }
        else
        {
            CashUpgradeButton.Disabled = false;
        }

        if (runData.Cash < saveManager.Data.ScoreUpgradeCost)
        {
            ScoreUpgradeButton.Disabled = true;
        }
        else
        {
            ScoreUpgradeButton.Disabled = false;
        }
    }

    private void OnCashUpgradePressed()
    {
        if (runData.AttemptTransaction((int)saveManager.Data.CashUpgradeCost))
        {
            saveManager.Data.CashMultiplier += 2;
            runData.Cash -= (int)saveManager.Data.CashUpgradeCost;
            saveManager.Data.CashUpgradeCost *= 2;
            saveManager.SaveGame();
            UpdateUI();
        }
        else
        {
            GD.PrintErr("You don't have enough cash!");
        }
    }

    private void OnScoreUpgradePressed()
    {
        if (runData.AttemptTransaction((int)saveManager.Data.ScoreUpgradeCost))
        {
            saveManager.Data.ScoreMultiplier += 2;
            runData.Cash -= (int)saveManager.Data.ScoreUpgradeCost;
            saveManager.Data.ScoreUpgradeCost *= 2;
            saveManager.SaveGame();
            UpdateUI();
        }
        else
        {
            GD.PrintErr("You don't have enough cash!");
        }
    }

    private void OnMainMenuPressed()
    {
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/MainMenu/main_menu.tscn");
        runData.ResetRun();
    }

    private void OnNewRunPressed()
    {
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/PlayScene/play_scene.tscn");
        runData.ResetRun();
    }

}
