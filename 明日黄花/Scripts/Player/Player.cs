public partial class Player : Node2D
{
    [Export] float jumpVelocity = 300f;
    [Export] float moveSpeed = 200f;

    #region Nodes
    PlayerStateMachine? stateMachine;
    CharacterBody2D? body;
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
        stateMachine = GetNode<PlayerStateMachine>("StateMachine");
        stateMachine.Setup(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        StateMachine.Update(delta);
        Body.Velocity = Speed;
        Body.MoveAndSlide();
        Speed = Body.Velocity;
    }


}