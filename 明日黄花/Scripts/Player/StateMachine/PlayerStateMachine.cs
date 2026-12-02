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

        // Ground / Airborne 的转换注册在父状态上，叶子状态（Idle/Run、Fall/Jump）自动继承。
        SetPermit(PlayerState.Ground, PlayerTrigger.Fall, PlayerState.Fall);
        SetPermit(PlayerState.Airborne, PlayerTrigger.Land, PlayerState.Idle);
    }

    public void SetupPlayerState(Node currentNode, PlayerState? superState = null)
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
}