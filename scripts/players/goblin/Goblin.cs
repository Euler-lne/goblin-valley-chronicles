using Godot;
using System;

public partial class Goblin : BaseCharacter
{
	public override void _Process(double delta)
	{
		direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		isAttack = Input.IsActionJustPressed("attack");
		if (Input.IsActionJustPressed("damage"))
			characterData.TakeDamage(10);
	}
	public override void _PhysicsProcess(double delta)
	{

	}



}
