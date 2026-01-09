using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class BaseStateMachine : Node
{
	[Export] private Enums.State startState;
	public AnimationPlayer animationPlayer;
	private Enums.State currentState;
	private readonly Dictionary<Enums.State, BaseState> stateDict = [];

	public override void _Ready() // Ready先执行子节点，所以可以直接获取子节点中的值
	{
		// Cast 将 IEnumerable 的元素强制转换为指定的类型。
		foreach (BaseState state in GetChildren().Cast<BaseState>())
		{
			state.Initialize(this, GetParent<Node>()); // 不能用Owner
			stateDict.Add(state.GetState(), state);
		}
		LaunchStateMachine();
	}

	public override void _EnterTree()
	{
		// 由于在父节点上所以要在EnterTree上
		animationPlayer = GetParent().GetNode<AnimationPlayer>("AnimationPlayer");
	}


	private void LaunchStateMachine()
	{
		currentState = startState;
		stateDict[currentState]?.OnStateEnter();
	}

	public override void _Process(double delta)
	{
		stateDict[currentState]?.OnStateFrameUpdate(delta);
	}

	public override void _PhysicsProcess(double delta)
	{
		stateDict[currentState]?.OnStatePhysicsUpdate(delta);
	}

	public void ChangeToState(Enums.State state)
	{
		if (!stateDict.ContainsKey(state))
		{
			GD.Print("不存在的状态 " + state.ToString());
			return;
		}
		if (state == currentState) return;
		GD.Print("状态转变: " + currentState + " -> " + state);
		stateDict[currentState].OnStateExit();
		currentState = state;
		stateDict[currentState].OnStateEnter();
	}
}
