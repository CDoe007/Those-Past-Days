using Core.StateMachine;


public partial class PlayerStateMachine : StateMachine<PlayerState, PlayerTrigger>
{

    public Player Player => player!;

    public Player? player;

    public void Setup(Player player)
    {
        Setup(PlayerState.Idle);
        this.player = player;
        SetupPlayerState(this);
        SetPermits();
    }

    void SetupPlayerState(Node currentNode, PlayerState? superState = null)
    {
        if (currentNode is PlayerStateBase playerState)
        {
            var state = playerState.State;
            if (superState is { } _superState)
                SetSubstateOf(_superState, state);
            Factory[state] = playerState;
            superState = state;
            playerState.Setup(Player);
        }
        foreach (var childNode in currentNode.GetChildren())
            SetupPlayerState(childNode, superState);
    }

    void SetPermits()
    {
        SetInitialTransition(PlayerState.Normal, PlayerState.Ground);
        SetInitialTransition(PlayerState.Ground, PlayerState.Idle);
        SetInitialTransition(PlayerState.Airborne, PlayerState.Fall);
        SetPermit(PlayerState.Ground, PlayerTrigger.Fall, PlayerState.Fall);
        SetPermit(PlayerState.Idle, PlayerTrigger.Run, PlayerState.Run);
        SetPermit(PlayerState.Run, PlayerTrigger.Stop, PlayerState.Idle);
        SetPermit(PlayerState.Ground, PlayerTrigger.Jump, PlayerState.Jump);
        SetPermit(PlayerState.Jump, PlayerTrigger.Fall, PlayerState.Fall);
        SetPermitDynamic(PlayerState.Airborne, PlayerTrigger.Land, () => Mathf.IsZeroApprox(Player.MoveDirection) ? PlayerState.Idle : PlayerState.Run);
        SetPermit(PlayerState.Normal, PlayerTrigger.Attack, PlayerState.Attack);
        SetPermit(PlayerState.Attack, PlayerTrigger.AttackExit, PlayerState.Normal);
    }
}
