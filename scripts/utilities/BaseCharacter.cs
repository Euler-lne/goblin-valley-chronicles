using Godot;
using System;

public partial class BaseCharacter : CharacterBody2D
{
    [Export] public float maxSpeed = 100.0f;    // 最大速度
    [Export] public float acceleration = 700.0f;  // 加速度
    [Export] public float deceleration = 450.0f; // 减速度
    [Export] protected CharacterData characterData;
    protected Vector2 direction;
    protected bool isAttack = false;

    private Sprite2D sprite2D;


    public override void _Ready()
    {
        sprite2D = GetNode<Sprite2D>("Sprite2D");
        characterData.SetOnHealthChange(() =>
        { GetNode<BaseStateMachine>("StateMachine").ChangeToState(Enums.State.HURT); });
    }

    public void Move(double delta, float speedRate = 1f)
    {
        // 获取时间增量（确保帧率无关的运动）
        float deltaF = (float)delta;
        // 水平翻转精灵（只在方向变化时更新）
        if (Mathf.Abs(direction.X) > 0.01f)
        {
            sprite2D.FlipH = direction.X < 0;
        }
        Velocity = direction.Length() > 0.1f ?
            Velocity.MoveToward(direction.Normalized() * maxSpeed * speedRate, acceleration * deltaF) :
            Velocity.MoveToward(Vector2.Zero, deceleration * deltaF);

        // 应用移动
        MoveAndSlide();
    }
    public bool IsMove() { return direction != Vector2.Zero; }
    public bool IsAttack() { return isAttack; }
}
