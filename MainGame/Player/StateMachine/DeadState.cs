using Godot;
using System;

public partial class DeadState : PlayerState
{
    public override void Enter()
    {
        Player.SetMovementDirection(0);
        Player.ApplyMovement(0);
    }

    public override void PhysicsUpdate(double delta)
    {
        Player.ApplyMovement(0);
    }


}
