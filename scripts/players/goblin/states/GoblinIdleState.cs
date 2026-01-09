using Godot;
using System;

public partial class GoblinIdleState : GoblinBaseState
{
    public override void OnStateEnter()
    {
        GetStateMachine().animationPlayer.Play("goblin_idle");
    }
    public override void OnStateFrameUpdate(double delta)
    {
        if (GetGoblin().IsMove())
        {
            GetStateMachine().ChangeToState(Enums.State.RUN);
        }
        if (GetGoblin().IsAttack())
        {
            GetStateMachine().ChangeToState(Enums.State.ATTACK);
        }
    }

    public override void OnStatePhysicsUpdate(double delta)
    {
    }

    public override void OnStateExit()
    {
    }
}