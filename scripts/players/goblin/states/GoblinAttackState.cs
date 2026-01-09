using Godot;
using System;

public partial class GoblinAttackState : GoblinBaseState
{
    public override void OnStateEnter()
    {
        GetStateMachine().animationPlayer.Play("goblin_attack");
    }
    public override void OnStateFrameUpdate(double delta)
    {
    }

    public override void OnStatePhysicsUpdate(double delta)
    {
    }

    public override void OnStateExit()
    {
    }

    public void AttackStateOver()
    {
        GetStateMachine().ChangeToState(Enums.State.IDLE);
    }
}