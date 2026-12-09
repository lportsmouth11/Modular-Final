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

    public override void _ExitTree()
    {
        GameEvents.CurrencyChanged -= UpdateCurrency;
        GameEvents.ScoreChanged -= UpdateScore;
    }

    private void UpdateCurrency(int currency)
    {
        CashLabel.Text = "Currency: " + currency;
    }

    private void UpdateScore(int score)
    {
        ScoreLabel.Text = "Score: " + score;
    }
}
