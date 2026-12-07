/// <summary>
/// 敌人基类：负责重力、击退外力与死亡。
/// 击退速度与运动速度分离存放，移动前才加和，保证 <see cref="CharacterBody2D.Velocity"/> 始终只表示自身运动。
/// </summary>
[GlobalClass]
public partial class EnemyBase : CharacterBody2D
{
    /// <summary>所有敌人自动加入的分组，供追踪类词条就近索敌。</summary>
    public const string GroupName = "Enemies";


    #region Nodes

    EnemyHealthManager? healthManager;

    EnemyTakeDamageManager? takeDamage;

    #endregion

    #region 对外输出参数

    public EnemyHealthManager HealthManager => healthManager!;

    public EnemyTakeDamageManager TakeDamage => takeDamage!;

    public Vector2 KnockbackVelocity;

    #endregion

    public override void _Ready()
    {
        AddToGroup(GroupName);

        healthManager = GetNode<EnemyHealthManager>("EnemyHealthManager");
        takeDamage = GetNode<EnemyTakeDamageManager>("EnemyTakeDamageManager");

        HealthManager.Setup(this);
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
        QueueFree();
    }
}
