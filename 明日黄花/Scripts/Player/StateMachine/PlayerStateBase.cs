using System.Diagnostics.CodeAnalysis;
using Core.ExtensionCanceledException;
using Core.StateMachine;

[GlobalClass]
public abstract partial class PlayerStateBase : Node, IState<PlayerState, PlayerTrigger>
{
    public abstract PlayerState State { get; }

    Player? player;

    public Player Player => player!;

    public CharacterBody2D Body => Player.Body;

    public PlayerStateMachine StateMachine => Player.StateMachine;

    protected float direction => Player.MoveDirection;

    public void Setup(Player player)
    {
        this.player = player;
    }

    public virtual void Enter(StateMachine<PlayerState, PlayerTrigger>.Transition transition)
    { }

    public virtual void Enter()
    { }

    public virtual void Exit(StateMachine<PlayerState, PlayerTrigger>.Transition transition)
    { }

    public virtual void Exit()
    { }

    public virtual void Update(double delta)
    {
    }

    public bool TryFire(PlayerTrigger trigger) => StateMachine.TryFire(trigger);

    public void TryFireAndThrowIfCanFire(PlayerTrigger trigger)
    {
        if (TryFire(trigger))
            ThrowOperationCanceledException(trigger);
    }

    [DoesNotReturn]
    void ThrowOperationCanceledException(PlayerTrigger trigger) => throw new StateFireCanceledException<PlayerState, PlayerTrigger>(StateMachine, trigger);
}