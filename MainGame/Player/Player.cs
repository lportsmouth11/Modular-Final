using Godot;
using System;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
    [Export] public float MoveSpeed = 300f;
    [Export] public int CurrentHealth = 3;

    private float MovementDirection;
    [Export] PackedScene BulletScene;

    public override void _Ready()
    {
        InputReader inputReader = GetNode<InputReader>("/root/InputReader");

        inputReader.MoveInput += OnMoveInput;
        inputReader.PlayerShoot += OnShoot;
    }

    public override void _ExitTree()
    {
        InputReader inputReader = GetNode<InputReader>("/root/InputReader");

        if (inputReader != null)
        {
            inputReader.MoveInput -= OnMoveInput;
            inputReader.PlayerShoot -= OnShoot;
        }
    }

    public async Task TakeDamage(int damage)
    {
        await AnimateDamageTaken();
        GameEvents.OnPlayerDamaged();

        if (CurrentHealth > 0)
        {
            CurrentHealth -= damage;
        }

        if (CurrentHealth <= 0)
        {
            GameEvents.OnPlayerDied();
        }
    }

    private void OnMoveInput(float direction)
    {
        MovementDirection = direction;
    }

    private void OnShoot()
    {
        Bullet bullet = BulletScene.Instantiate<Bullet>();
        GameEvents.OnPlayerShot();

        GetTree().CurrentScene.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity = new Vector2(MovementDirection * MoveSpeed, 0);

        MoveAndSlide();
    }


    private async Task AnimateDamageTaken()
    {
        var PlayerPoly = GetNode<Polygon2D>("Polygon2D");
        var DefaultColor = PlayerPoly.Color;

        PlayerPoly.Color = Colors.Red;
        await ToSignal(GetTree().CreateTimer(0.1), "timeout");
        PlayerPoly.Color = DefaultColor;
    }
}
