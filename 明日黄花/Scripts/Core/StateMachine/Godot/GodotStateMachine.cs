#if GODOT4

using Godot;

namespace Core.StateMachine.Godot;

public abstract partial class GodotStateMachine<TState, TTrigger> : Node where TState : notnull where TTrigger : notnull
{
    public enum UpdateMode
    {
        Idle,
        Physics,
        Manual,
    }

    /// <summary>
    /// 驱动方式。默认 <see cref="UpdateMode.Manual"/>：由拥有者调用 <see cref="Update(double)"/>。
    /// 若改成 Idle/Physics，就必须停止手动 Tick，否则状态每帧会更新两次。
    /// </summary>
    [Export] protected UpdateMode updateMode = UpdateMode.Manual;

    protected StateMachine<TState, TTrigger> stateMachine;

    protected double delta;

    public StateMachine<TState, TTrigger>.StateFactory Factory { get; private set; }

    protected abstract TState defaultState { get; }

    public override void _Process(double delta)
    {
        if (updateMode == UpdateMode.Idle)
            Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (updateMode == UpdateMode.Physics)
            Update(delta);
    }

    public GodotStateMachine()
    {
        var wrapper = new StateMachine<TState, TTrigger>(defaultState);
        var factory = new GodotStateFactory(this, wrapper);
        wrapper.SetFactory(factory);

        Factory = factory;
        stateMachine = wrapper;
    }

    /// <summary>推进一帧（内部调用 Stateless 的 Activate，当前状态的 OnActivate 会执行 TickState）。</summary>
    public void Update(double newDelta)
    {
        delta = newDelta;
        stateMachine.Activate();
    }

    internal double Delta => delta;

    public TState CurrentState => stateMachine.CurrentState;

    public void SetSubstateOf(TState state, TState substate)
    {
        stateMachine.SetSubstateOf(state, substate);
    }

    public void SetOnEntryFrom(TState state, TTrigger trigger, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnEntryFrom(state, trigger, action);
    }

    public void SetOnEntry(TState state, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnEntry(state, action);
    }

    public void SetOnEntry(TState state, System.Action action)
    {
        stateMachine.SetOnEntry(state, action);
    }

    public void SetOnExit(TState state, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetOnExit(state, action);
    }

    public void SetOnExit(TState state, System.Action action)
    {
        stateMachine.SetOnExit(state, action);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState)
    {
        stateMachine.SetPermit(state, trigger, targetState);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState, System.Func<bool> condition)
    {
        stateMachine.SetPermit(state, trigger, targetState, condition);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, System.Func<TState> targetStateFunc)
    {
        stateMachine.SetPermitDynamic(state, trigger, targetStateFunc);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, System.Func<TState> targetStateFunc, System.Func<bool> condition)
    {
        stateMachine.SetPermitDynamic(state, trigger, targetStateFunc, condition);
    }

    public void SetPermitReentry(TState state, TTrigger trigger)
    {
        stateMachine.SetPermitReentry(state, trigger);
    }

    public void SetPermitReentry(TState state, TTrigger trigger, System.Func<bool> condition)
    {
        stateMachine.SetPermitReentry(state, trigger, condition);
    }

    public void SetInitialTransition(TState state, TState substate)
    {
        stateMachine.SetInitialTransition(state, substate);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, System.Action action)
    {
        stateMachine.SetInternalTransition(state, trigger, action);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetInternalTransition(state, trigger, action);
    }

    public void SetTransitioned(System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetTransitioned(action);
    }

    public void SetTransition(System.Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.SetTransition(action);
    }

    public bool CanFire(TTrigger trigger)
    {
        return stateMachine.CanFire(trigger);
    }

    public bool TryFire(TTrigger trigger)
    {
        return stateMachine.TryFire(trigger);
    }

    public void Fire(TTrigger trigger)
    {
        stateMachine.Fire(trigger);
    }

    public bool IsInState(TState state)
    {
        return stateMachine.IsInState(state);
    }


    public class GodotStateFactory : StateMachine<TState, TTrigger>.StateFactory
    {
        readonly GodotStateMachine<TState, TTrigger> owner;

        public GodotStateFactory(GodotStateMachine<TState, TTrigger> owner, StateMachine<TState, TTrigger> wrapper) : base(wrapper)
        {
            this.owner = owner;
        }

        public new IGodotState<TState, TTrigger> this[TState stateType]
        {
            get => (IGodotState<TState, TTrigger>)GetState(stateType);
            set => SetState(stateType, value);
        }

        public override void AddState(TState stateType, IState<TState, TTrigger> state)
        {
            if (!StateDictionary.TryAdd(stateType, state))
                return;

            StateMachine.Configure(stateType)
                .OnEntry(() => this[stateType].Enter())
                .OnEntry(transition => this[stateType].Enter(transition))
                .OnExit(() => this[stateType].Exit())
                .OnExit(transition => this[stateType].Exit(transition))
                .OnActivate(() => this[stateType].Update(owner.Delta));
        }
    }
}
#endif