public partial class Player : Node2D
{
    #region Nodes
    PlayerStateMachine? stateMachine;
    CharacterBody2D? body;
    #endregion

    #region 对外输出参数
    public PlayerStateMachine StateMachine => stateMachine!;
    public CharacterBody2D Body => body!;
    public Vector2 Speed;
    public Facings Facing;
    #endregion
    public override void _Ready()
    {
        stateMachine = GetNode<PlayerStateMachine>("StateMachine");
        stateMachine.Setup(this);
        body = GetNode<CharacterBody2D>("CharacterBody2D");
    }

}