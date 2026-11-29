using System.ComponentModel.DataAnnotations;
using Core.StateMachine.Godot;

public abstract partial class PlayerStateBase : Node, IGodotState<PlayerState, PlayerTrigger>
{
    public abstract PlayerState State { get; }

    Player? player;

    public Player Player => player!;

    public void Setup(Player player)
    {
        this.player = player;
    }

    public virtual void Enter(PlayerState Source, PlayerTrigger Trigger, PlayerState Destination)
    { }

    public virtual void Enter()
    { }

    public virtual void Exit(PlayerState Source, PlayerTrigger Trigger, PlayerState Destination)
    { }

    public virtual void Exit()
    { }

    public virtual void Update(double delta)
    { }
}