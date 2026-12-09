using Godot;
using System;

public partial class GameOver : Control
{
    [Export] private Label ScoreLabel;
    [Export] private Label CashLabel;
    [Export] private Button ShopButton;

    public override void _Ready()
    {
        ShopButton.Pressed += OnShopButtonPressed;
        RunData runData = GetNode<RunData>("/root/RunData");

        ScoreLabel.Text = $"Score: {runData.FinalScore}";
        CashLabel.Text = $"Cash earned: {runData.FinalCash}";
        if (runData.CheckHighScore())
        {
            ScoreLabel.Text = $"Score: {runData.FinalScore} High Score!";
        }
    }

    private void OnShopButtonPressed()
    {
        GetTree().ChangeSceneToFile("res://MainGame/Scenes/Shop/shop.tscn");
    }

}
