using Godot;
using System;

public partial class InputReader : Node
{
    public event Action<float> MoveInput;
    public event Action PlayerShoot;

    public override void _Process(double delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");

        MoveInput?.Invoke(direction);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("shoot"))
        {
            PlayerShoot?.Invoke();
        }
    }

}
