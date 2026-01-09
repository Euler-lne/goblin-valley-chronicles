using Godot;
using System;

public partial class GoblinBaseState : BaseState
{
    private AnimationTree animTree;

    public override void Initialize(BaseStateMachine stateMachine, Node stateOwner)
    {
        base.Initialize(stateMachine, stateOwner);

        if (stateOwner is not Goblin)
            GD.PrintErr("状态所有者不是Goblin类型！");

        if (stateMachine is not GoblinStateMachine)
            GD.PrintErr("状态机不是GoblinStateMachine类型！");
    }
    protected GoblinStateMachine GetStateMachine()
    {
        return (GoblinStateMachine)stateMachine;
    }
    protected Goblin GetGoblin()
    {
        return (Goblin)stateOwner;
    }
    public override void OnStateEnter()
    {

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
}