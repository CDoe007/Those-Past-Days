using Core.StateMachine.Godot;


public partial class PlayerStateMachine : GodotStateMachine<PlayerState, PlayerTrigger>
{
    protected override PlayerState defaultState => PlayerState.Idle;

    public Player Player => player!;

    public Player? player;

    public void Setup(Player player)
    {
        this.player = player;
        SetupPlayerState(this);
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