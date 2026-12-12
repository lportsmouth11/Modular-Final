using Godot;
using System;

public partial class GameOver : Control
{
    [Export] private Label WaveLabel;
    [Export] private Label ScoreLabel;
    [Export] private Label CashLabel;
    [Export] private Button ShopButton;
    RunData runData;

    public override void _Ready()
    {
        ShopButton.Pressed += OnShopButtonPressed;
        GameEvents.UpdateUI += UpdateUI;

        runData = GetNode<RunData>("/root/RunData");
        GameEvents.OnUpdateUI(runData.FinalScore, runData.FinalCash, runData.FinalWave);
    }

    public override void _ExitTree()
    {
        GameEvents.UpdateUI -= UpdateUI;
    }

    private void UpdateUI(int _number1, int _number2, int _number3)
    {
        GD.Print(_number1);
        GD.Print(_number2);
        ScoreLabel.Text = $"Score: {_number1}";
        CashLabel.Text = $"Cash earned: {_number2}";
        WaveLabel.Text = $"Wave you died on: {_number3}";

        GD.Print($"GameOver wave number: {_number3}");

        if (runData.CheckHighScore())
        {
            ScoreLabel.Text = $"Score: {_number1} - High Score!";
        }

        if (runData.CheckHighestWave())
        {
            WaveLabel.Text = $"Wave you died on: {_number3} - New Record!";
        }
    }


    private void OnShopButtonPressed()
    {
        GameEvents.OnButtonClicked();
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/Shop/shop.tscn");
    }

}
