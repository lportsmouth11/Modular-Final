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

        GameEvents.UpdateUI += UpdateUI;

        CashUpgradeButton.Pressed += OnCashUpgradePressed;
        ScoreUpgradeButton.Pressed += OnScoreUpgradePressed;

        MainMenu.Pressed += OnMainMenuPressed;
        NewRun.Pressed += OnNewRunPressed;

        GameEvents.OnUpdateUI(runData.Cash, saveManager.Data.CashUpgradeCost, saveManager.Data.ScoreUpgradeCost);
    }

    public override void _ExitTree()
    {
        GameEvents.UpdateUI -= UpdateUI;
    }

    
    private void UpdateUI(int _number1, int _number2, int _number3)
    {
        CashLabel.Text = $"${runData.Cash}";
        CashUpgradeButton.Text = $"Upgrade Cash Earned - Cost: {_number2}";
        ScoreUpgradeButton.Text = $"Score Earned - Cost: {_number3}";

        if (runData.Cash < _number2)
        {
            CashUpgradeButton.Disabled = true;
        }
        else
        {
            CashUpgradeButton.Disabled = false;
        }

        if (runData.Cash < _number3)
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
        GameEvents.OnButtonClicked();
        if (runData.AttemptTransaction(saveManager.Data.CashUpgradeCost))
        {
            saveManager.Data.CashMultiplier += 0.15f;
            runData.Cash -= saveManager.Data.CashUpgradeCost;
            saveManager.Data.CashUpgradeCost *= 2;
            saveManager.SaveGame();
            GameEvents.OnUpdateUI(runData.Cash, saveManager.Data.CashUpgradeCost, saveManager.Data.ScoreUpgradeCost);

        }
        else
        {
            GD.PrintErr("You don't have enough cash!");
        }
    }

    private void OnScoreUpgradePressed()
    {
        GameEvents.OnButtonClicked();
        if (runData.AttemptTransaction(saveManager.Data.ScoreUpgradeCost))
        {
            saveManager.Data.ScoreMultiplier += 0.15f;
            runData.Cash -= saveManager.Data.ScoreUpgradeCost;
            saveManager.Data.ScoreUpgradeCost *= 2;
            saveManager.SaveGame();
            GameEvents.OnUpdateUI(runData.Cash, saveManager.Data.CashUpgradeCost, saveManager.Data.ScoreUpgradeCost);
        }
        else
        {
            GD.PrintErr("You don't have enough cash!");
        }
    }

    private void OnMainMenuPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/MainMenu/main_menu.tscn");
        runData.ResetRun();
    }

    private void OnNewRunPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/PlayScene/play_scene.tscn");
        runData.ResetRun();
    }

}
