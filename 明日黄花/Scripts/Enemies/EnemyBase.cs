using Core.AttributeSet;
using Core.ComponentModel;

/// <summary>
/// 敌人基类：负责重力、击退外力与死亡，并把初始化、逐帧、死亡时机派发给词条。
/// 击退速度存放在黑板的 <see cref="KnockbackVelocity"/> 上，移动前才与 <see cref="Speed"/> 加和，保证 <see cref="CharacterBody2D.Velocity"/> 始终只表示自身运动。
/// </summary>
[GlobalClass]
public partial class EnemyBase : CharacterBody2D, ICombatant
{
    /// <summary>所有敌人自动加入的分组，供追踪类词条就近索敌。</summary>
    public const string GroupName = "Enemies";


    #region Exports

    [Export] ModifierContainerConfig? modsConfig;

    #endregion


    #region Nodes

    EnemyHealthManager? healthManager;

    EnemyTakeDamageManager? takeDamage;

    EnemyKnockbackManager? knockbackManager;

    EnemyHurtbox? hurtbox;

    #endregion

    #region 其他运行时参数

    #endregion

    #region 对外输出参数

    public EnemyHealthManager HealthManager => healthManager!;

    public EnemyTakeDamageManager TakeDamage => takeDamage!;

    public EnemyKnockbackManager KnockbackManager => knockbackManager!;

    public ModifierContainer ModifierContainer { get; init; }

    public ModifierContainerSet ModifierContainerSet { get; init; }

    public AttributeSet Attributes { get; init; }

    public Vector2 Speed { get; set; }

    public bool IsDead { get; private set; }

    #endregion

    public EnemyBase()
    {
        Attributes = new();
        ModifierContainer = new();
        ModifierContainerSet = new(ModifierContainer);
        ((IModifierContainerNode)Attributes).AddChild(this);
    }

    public override void _Ready()
    {
        AddToGroup(GroupName);
        EnemyRegistry.Register(this);

        healthManager = GetNode<EnemyHealthManager>("EnemyHealthManager");
        takeDamage = GetNode<EnemyTakeDamageManager>("EnemyTakeDamageManager");
        knockbackManager = GetNode<EnemyKnockbackManager>("EnemyKnockbackManager");
        hurtbox = GetNode<EnemyHurtbox>("Hurtbox");

        HealthManager.Setup(this, this);
        TakeDamage.Setup(HealthManager, this);
        KnockbackManager.Setup(this);
        hurtbox.Setup(this);

        // 先建黑板，击退词条才有槽位可写。
        Attributes.AddValue(new KnockbackVelocity(Vector2.Zero));

        modsConfig!.AddRangeTo(ModifierContainer);

        foreach (var init in ((IModifierContainer)this).GetModifiers<CombatInit>())
            init.OnInit(this);
    }

    public override void _ExitTree()
    {
        EnemyRegistry.Unregister(this);
        base._ExitTree();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDead)
            return;

        // 重力只作用在自身运动速度上，击退速度始终单独存放。
        Speed = ApplyGravity(Speed, delta);

        // 逐帧词条在最终移动前运行：减速、持续位移等可以直接改写 Speed。
        foreach (var update in ((IModifierContainer)this).GetModifiers<CombatUpdate>().ToArray())
            update.OnUpdate(this, delta);

        if (IsDead)
            return;

        MoveAndSlideWithKnockback();
    }

    /// <summary>把黑板上的击退速度与运动速度加和后移动，再把击退速度分离出来。</summary>
    protected void MoveAndSlideWithKnockback()
    {
        var knockback = Attributes.GetValue<KnockbackVelocity>().CurrentValue.Value;
        Velocity = Speed + knockback;
        ApplyMove();
        Speed = Velocity - knockback;
    }

    public virtual void ApplyMove()
    {
        MoveAndSlide();
    }

    protected Vector2 ApplyGravity(Vector2 velocity, double delta)
    {
        if (!IsOnFloor())
            velocity += GetGravity() * (float)delta;

        return velocity;
    }

    protected internal virtual void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        // 先快照：死亡词条可能在 OnDeath 里增删容器内的其它词条。
        foreach (var death in ((IModifierContainer)this).GetModifiers<CombatDeath>().ToArray())
            death.OnDeath(this);

        SetPhysicsProcess(false);
        QueueFree();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
            ModifierContainer.Dispose();

        base._Notification(what);
    }

    /// <summary>
    /// 受击入口：按组件类型把命中信息分派给受伤、击退管理器。
    /// 敌人只处理 <see cref="DamageInfoForEnemy"/> / <see cref="KnockbackInfoForEnemy"/>，
    /// 玩家侧的 <c>*ForPlayer</c> 类型会被静默忽略。
    /// </summary>
    public ComponentContainer<IHitResult> OnHitReceive(ComponentContainer<IHitInfo> hitInfo)
    {
        var hitResults = new ComponentContainer<IHitResult>();
        if (hitInfo is null || IsDead || IsQueuedForDeletion())
            return hitResults;

        var damageApplied = true;
        foreach (var component in hitInfo.GetComponents())
        {
            if (component is not DamageInfoForEnemy damageInfo)
                continue;

            if (takeDamage is null)
            {
                damageApplied = false;
                continue;
            }

            var damageResult = takeDamage.TakeDamage(damageInfo);
            hitResults.AddComponent(damageResult);
            damageApplied &= damageResult.IsDamageApplied;
        }

        if (!damageApplied)
            return hitResults;

        foreach (var component in hitInfo.GetComponents())
        {
            if (component is not KnockbackInfoForEnemy knockbackInfo || knockbackManager is null)
                continue;

            IKnockback knockback = knockbackInfo;
            hitResults.AddComponent(knockbackManager.ApplyKnockback(ref knockback));
        }

        return hitResults;
    }

    /// <summary>把自身位置作为受击信息暴露给发送方，供其计算击退方向。</summary>
    public ComponentContainer<IHitReceiverInfo> GetHitReceiverInfo()
    {
        var receiverInfo = new ComponentContainer<IHitReceiverInfo>();
        receiverInfo.AddComponent(new PositionInfo(GlobalPosition.X, GlobalPosition.Y));
        return receiverInfo;
    }
}
