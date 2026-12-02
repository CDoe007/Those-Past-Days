public partial class Player : Node2D
{
    [Export] float jumpVelocity = 300f;
    [Export] float moveSpeed = 200f;

    #region Nodes
    PlayerStateMachine? stateMachine;
    CharacterBody2D? body;
    AnimatedSprite2D? sprite;
    #endregion

    #region 对外输出参数
    public PlayerStateMachine StateMachine => stateMachine!;
    public CharacterBody2D Body => body!;
    public Vector2 Speed;
    public Facings Facing;
    public float MoveDirection => Input.GetAxis("RunLeft", "RunRight");

    public float JumpVelocity => jumpVelocity;
    public float MoveSpeed => moveSpeed;
    #endregion
    public override void _Ready()
    {
        body = GetNode<CharacterBody2D>("CharacterBody2D");
        sprite = GetNode<AnimatedSprite2D>("CharacterBody2D/AnimatedSprite2D");
        stateMachine = GetNode<PlayerStateMachine>("StateMachine");
        stateMachine.Setup(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        StateMachine.Update(delta);
        Body.Velocity = Speed;
        Body.MoveAndSlide();
        Speed = Body.Velocity;
        UpdateAnimation();
    }

    /// <summary>
    /// 按当前状态切换动画，并跟随移动方向翻转朝向。
    /// </summary>
    void UpdateAnimation()
    {
        if (sprite is null)
            return;

        string? animation = StateMachine.CurrentState switch
        {
            PlayerState.Idle => "idle",
            PlayerState.Run => "run",
            PlayerState.Jump => "jump",
            PlayerState.Fall => "fall",
            _ => null,
        };

        if (animation is not null && sprite.Animation != animation)
            sprite.Play(animation);

        if (MoveDirection > 0.01f)
            sprite.FlipH = false;
        else if (MoveDirection < -0.01f)
            sprite.FlipH = true;
    }


}