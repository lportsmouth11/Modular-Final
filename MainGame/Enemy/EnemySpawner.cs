using Godot;
using System;

public partial class EnemySpawner : Node2D
{
    [Export] public PackedScene EnemyScene;
    private Godot.Collections.Array<Enemy> enemies = new();

    [Export] public int Rows = 3;
    [Export] public int Columns = 6;

    [Export] public float HorizontalSpacing = 100f;
    [Export] public float VerticalSpacing = 75f;

    [Export] public float StartingMoveSpeed = 50f;
    [Export] public float SpeedIncrease = 2f;
    private float CurrentMoveSpeed;

    [Export] public float MoveDistance = 300f;
    [Export] public float DropDistance = 20f;

    [Export] public float ShootInterval = 1.5f;
    private Timer ShootTimer;

    private Vector2 StartingPosition;
    private int direction = 1;
    private float distanceMoved = 0f;

    private int currentWave = 1;
    private int enemiesAlive = 0;

    public override void _Process(double delta)
    {
        float movement = CurrentMoveSpeed * (float)delta * direction;

        Position += new Vector2(movement, 0);

        distanceMoved += Mathf.Abs(movement); // Adds the absolute value to distance moved

        if (distanceMoved >= MoveDistance)
        {
            direction *= -1;

            distanceMoved = 0f;

            Position += new Vector2(0, DropDistance);
        }
    }


    public override void _Ready()
    {
        StartingPosition = Position;

        ShootTimer = new Timer();
        ShootTimer.WaitTime = ShootInterval;
        ShootTimer.Timeout += OnShootTimerTimeout;
        AddChild(ShootTimer);
        ShootTimer.Start();

        CallDeferred(MethodName.SpawnWave);
    }

    private void SpawnWave()
    {
        CurrentMoveSpeed = StartingMoveSpeed + ((currentWave - 1) * SpeedIncrease);
        GD.Print(CurrentMoveSpeed);

        Position = StartingPosition;
        direction = 1;
        distanceMoved = 0f;
        enemies.Clear();

        GameEvents.OnWaveChanged(currentWave);

        enemiesAlive = 0;

        for (int row = 0; row < Rows; row ++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Enemy enemy = EnemyScene.Instantiate<Enemy>();

                AddChild(enemy);

                enemy.Position = new Vector2(column * HorizontalSpacing, row * VerticalSpacing);

                enemy.Died += OnEnemyDied;

                enemies.Add(enemy);

                enemiesAlive++;
            }
        }
    }

    private void OnShootTimerTimeout()
    {
        if (enemies.Count == 0)
        {
            return;
        }

        int RandomIndex = GD.RandRange(0, enemies.Count - 1);

        enemies[RandomIndex].Shoot();
    }

    private void OnEnemyDied(Enemy enemy)
    {
        enemiesAlive--;

        enemies.Remove(enemy);

        if (enemiesAlive <= 0)
        {
            currentWave += 1;
            CallDeferred(nameof(SpawnWave));
        }
    }
}
