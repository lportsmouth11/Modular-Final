using Godot;
using System;

public partial class MovingState : PlayerState
{
    public override void PhysicsUpdate(double delta)
    {
        if (Player.MovementDirection == 0)
        {
            StateMachine.ChangeState(StateMachine.Idle);
            return;
        }

        Player.ApplyMovement(Player.MovementDirection);
    }

}
