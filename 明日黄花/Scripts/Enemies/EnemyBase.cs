using Core.ComponentModel;

/// <summary>
/// 敌人基类：负责重力、击退外力与死亡。
/// 击退速度与运动速度分离存放，移动前才加和，保证 <see cref="CharacterBody2D.Velocity"/> 始终只表示自身运动。
/// </summary>
[GlobalClass]
public partial class EnemyBase : CharacterBody2D, IHitReceiver, IModifierContainerNode
{
    /// <summary>所有敌人自动加入的分组，供追踪类词条就近索敌。</summary>
    public const string GroupName = "Enemies";


    #region Nodes

    EnemyHealthManager? healthManager;

    EnemyTakeDamageManager? takeDamage;

    EnemyKnockbackManager? knockbackManager;

    EnemyHurtbox? hurtbox;

    #endregion

    #region 对外输出参数

    public EnemyHealthManager HealthManager => healthManager!;

    public EnemyTakeDamageManager TakeDamage => takeDamage!;

    public EnemyKnockbackManager KnockbackManager => knockbackManager!;

    public ModifierContainer ModifierContainer { get; init; }

    public ModifierContainerSet ModifierContainerSet { get; init; }


    public Vector2 KnockbackVelocity;

    #endregion

    public EnemyBase()
    {
        ModifierContainer = new();
        ModifierContainerSet = new(ModifierContainer);
    }

    public override void _Ready()
    {
        AddToGroup(GroupName);

        healthManager = GetNode<EnemyHealthManager>("EnemyHealthManager");
        takeDamage = GetNode<EnemyTakeDamageManager>("EnemyTakeDamageManager");
        knockbackManager = GetNode<EnemyKnockbackManager>("EnemyKnockbackManager");
        hurtbox = GetNode<EnemyHurtbox>("Hurtbox");

        HealthManager.Setup(this);
        takeDamage.Setup(HealthManager, this);
        hurtbox.Setup(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        ApplyGravity(ref velocity, delta);
        Velocity = velocity;
        MoveAndSlideWithKnockback();
    }

    /// <summary>把击退速度与运动速度加和后移动，再把击退速度分离出来。</summary>
    protected void MoveAndSlideWithKnockback()
    {
        Velocity += KnockbackVelocity;
        ApplyMove();
        Velocity -= KnockbackVelocity;
    }

    public virtual void ApplyMove()
    {
        MoveAndSlide();
    }

    protected void ApplyGravity(ref Vector2 velocity, double delta)
    {
        if (!IsOnFloor())
            velocity += GetGravity() * (float)delta;
    }

    public void ApplyKnockback(Vector2 velocity) => KnockbackVelocity = velocity;

    protected internal virtual void Die()
    {
        SetPhysicsProcess(false);
        QueueFree();
    }

    /// <summary>
    /// 受击入口：按组件类型把命中信息分派给受伤、击退管理器。
    /// 敌人只处理 <see cref="DamageInfoForEnemy"/> / <see cref="KnockbackInfoForEnemy"/>，
    /// 玩家侧的 <c>*ForPlayer</c> 类型会被静默忽略。
    /// </summary>
    public ComponentContainer<IHitResult> OnHitReceive(ComponentContainer<IHitInfo> hitInfo)
    {
        var hitResults = new ComponentContainer<IHitResult>();
        if (hitInfo is null || IsQueuedForDeletion())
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
