using Godot;
using System;

public partial class Ui : CanvasLayer
{
    [Export] private Label CashLabel;
    [Export] private Label ScoreLabel;

    public override void _Ready()
    {
        GameEvents.CurrencyChanged += UpdateCurrency;
        GameEvents.ScoreChanged += UpdateScore;
    }

    private void UpdateCurrency(int currency)
    {
        GD.Print("UI received currency: " + currency);
        CashLabel.Text = "Currency: " + currency;
    }

    private void UpdateScore(int score)
    {
        GD.Print("UI received score: " + score);
        ScoreLabel.Text = "Score: " + score;
    }
}
