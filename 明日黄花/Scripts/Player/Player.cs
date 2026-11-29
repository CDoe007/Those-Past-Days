public partial class Player : Node2D
{
    PlayerStateMachine? playerStateMachine;
    public override void _Ready()
    {
        playerStateMachine = GetNode<PlayerStateMachine>("StateMachine");
        playerStateMachine.Setup(this);
    }
}