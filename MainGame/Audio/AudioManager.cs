using Godot;
using System;

public partial class AudioManager : Node
{
    [Export] private AudioStreamPlayer EnemyDestroyedSound;
    [Export] private AudioStreamPlayer PlayerShotSound;
    [Export] private AudioStreamPlayer PlayerDamagedSound;
    [Export] private AudioStreamPlayer ClickSound;

    public override void _Ready()
    {
        GameEvents.EnemyDestroyed += OnEnemyDestroyed;
        GameEvents.PlayerShot += OnPlayerShot;
        GameEvents.PlayerDamaged += OnPlayerDamaged;
        GameEvents.ButtonClicked += OnButtonClicked;

    }

    public override void _ExitTree()
    {
        GameEvents.EnemyDestroyed -= OnEnemyDestroyed;
        GameEvents.PlayerShot -= OnPlayerShot;
        GameEvents.PlayerDamaged -= OnPlayerDamaged;
        GameEvents.ButtonClicked -= OnButtonClicked;
    }
    
    private void OnEnemyDestroyed(int currency, int score)
    {
        EnemyDestroyedSound.Play();
    }

    private void OnPlayerShot()
    {
        PlayerShotSound.Play();
    }

    private void OnPlayerDamaged()
    {
        PlayerDamagedSound.Play();
    }

    private void OnButtonClicked()
    {
        ClickSound.Play();
    }

}
