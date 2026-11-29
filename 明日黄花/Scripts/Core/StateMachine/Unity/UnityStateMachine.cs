#if UNITY_2022_2_OR_NEWER

using UnityEngine;

namespace Core.StateMachine.Unity
{
    /// <summary>
    /// Unity 版的状态机外壳（对应 Godot 工程的 <c>GodotStateMachine</c>，底层同样是 Stateless）。
    /// <para>
    /// 与 Godot 版的三点差异：
    /// 1. Godot 用 <c>_Process/_PhysicsProcess</c> 自动驱动；Unity 里默认 <see cref="UpdateMode.Manual"/>，
    ///    由拥有者（例如 <c>Player</c>）每帧调用 <see cref="Tick"/>，避免和 Unity 的生命周期叠加成每帧两次。
    /// 2. 初始化收敛到 <see cref="EnsureInitialized"/>：Awake 和 Setup 谁先到都不会拿到空工厂。
    /// 3. 状态对象不再是“场景里按类型查找的节点”，而是子物体上的 <see cref="IUnityState{TState,TTrigger}"/> 组件，
    ///    由子类在 Setup 里注册。
    /// </para>
    /// </summary>
    public abstract partial class UnityStateMachine<TState, TTrigger> : MonoBehaviour
        where TState : notnull
        where TTrigger : notnull
    {
        public enum UpdateMode
        {
            Idle,
            Physics,
            Manual,
        }

        /// <summary>
        /// 驱动方式。默认 <see cref="UpdateMode.Manual"/>：由拥有者调用 <see cref="Tick(double)"/>。
        /// 若改成 Idle/Physics，就必须停止手动 Tick，否则状态每帧会更新两次。
        /// </summary>
        [Tooltip("驱动方式：Manual 由拥有者调用 Tick（默认）；改成 Idle/Physics 时必须停止手动 Tick，否则每帧会更新两次。")]
        [SerializeField]
        protected UpdateMode updateMode = UpdateMode.Manual;

        protected StateMachine<TState, TTrigger> stateMachine;
        protected double delta;

        /// <summary>状态对象工厂（状态实体是子物体上的组件）。</summary>
        public StateMachine<TState, TTrigger>.StateFactory Factory { get; private set; }

        protected abstract TState defaultState { get; }

        protected virtual void Awake()
        {
            EnsureInitialized();
        }

        protected virtual void Update()
        {
            if (updateMode == UpdateMode.Idle)
                Tick(Time.deltaTime);
        }

        protected virtual void FixedUpdate()
        {
            if (updateMode == UpdateMode.Physics)
                Tick(Time.fixedDeltaTime);
        }

        /// <summary>
        /// 幂等初始化：Setup 可能早于本组件的 Awake。
        /// 以 <c>stateMachine != null</c> 作为初始化标志，构造成功之后才赋值，避免「初始化到一半失败后永远空引用」。
        /// </summary>
        protected void EnsureInitialized()
        {
            if (stateMachine != null)
                return;

            var wrapper = new StateMachine<TState, TTrigger>(defaultState);
            var factory = new UnityStateFactory(this, wrapper);
            wrapper.SetFactory(factory);

            Factory = factory;
            stateMachine = wrapper;
        }

        [SerializeField] TState State;

        /// <summary>推进一帧（内部调用 Stateless 的 Activate，当前状态的 OnActivate 会执行 TickState）。</summary>
        public void Tick(double newDelta)
        {
            State = stateMachine.CurrentState;
            EnsureInitialized();
            delta = newDelta;
            stateMachine.Activate();
        }

        internal double Delta => delta;

        public TState CurrentState
        {
            get
            {
                EnsureInitialized();
                return stateMachine.CurrentState;
            }
        }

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

        /// <summary>
        /// 复刻 Godot 版的 GodotStateFactory：注册状态时同时挂 Enter/Exit 的两个重载，
        /// 并用 <c>OnActivate</c> 把「每帧 Update」接到当前状态上。
        /// </summary>
        public class UnityStateFactory : StateMachine<TState, TTrigger>.StateFactory
        {
            readonly UnityStateMachine<TState, TTrigger> owner;

            public UnityStateFactory(UnityStateMachine<TState, TTrigger> owner, StateMachine<TState, TTrigger> wrapper) : base(wrapper)
            {
                this.owner = owner;
            }

            public new IUnityState<TState, TTrigger> this[TState stateType]
            {
                get => (IUnityState<TState, TTrigger>)GetState(stateType);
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
                    .OnActivate(() => this[stateType].Tick(owner.Delta));
            }
        }
    }
}
#endif