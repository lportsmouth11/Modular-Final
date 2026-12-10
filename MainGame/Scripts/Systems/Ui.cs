using Godot;
using System;

public partial class Ui : CanvasLayer
{
    [Export] private Label CashLabel;
    [Export] private Label ScoreLabel;
    [Export] private Label WaveLabel;

    public override void _Ready()
    {
        GameEvents.CurrencyChanged += UpdateCurrency;
        GameEvents.ScoreChanged += UpdateScore;
        GameEvents.WaveChanged += UpdateWave;
    }

    public override void _ExitTree()
    {
        GameEvents.CurrencyChanged -= UpdateCurrency;
        GameEvents.ScoreChanged -= UpdateScore;
        GameEvents.WaveChanged -= UpdateWave;
    }

    private void UpdateCurrency(int currency)
    {
        CashLabel.Text = "$" + currency;
    }

    private void UpdateScore(int score)
    {
        ScoreLabel.Text = "Score: " + score;
    }

    private void UpdateWave(int wave)
    {
        WaveLabel.Text = $"Current Wave: {wave}";
        GD.Print($"UI label wave {wave}");
    }
}
