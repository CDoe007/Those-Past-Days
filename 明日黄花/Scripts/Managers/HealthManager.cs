/// <summary>
/// 血量管理器基类：持有 <see cref="HP"/> 资源，并在 <see cref="Hurt"/> 里统一收口受伤。
/// 收口顺序：<see cref="IBeforeHurt"/> 通知 → <see cref="IHurtCalculate"/> 管道计算载荷 → 子类 <see cref="ApplyHurt"/> 结算。
/// 场景里的 <c>sub_resource</c> 会被所有实例共用，因此这里复制一份，保证每个角色独立血量。
/// </summary>
[GlobalClass]
public abstract partial class HealthManager : Node
{
    [Export] HP? hp;

    Node? owner;
    IModifierContainer? container;

    /// <summary>血量归属的角色节点。</summary>
    public Node HealthOwner => owner!;

    public HP HP => hp!;

    /// <summary>宿主上的词条容器；受伤钩子与计算管道都从这里取。</summary>
    public IModifierContainer Container => container!;


    public override void _Ready()
    {
        if (hp is null)
        {
            GD.PushError($"{GetPath()} 缺少 HP 资源，无法结算血量。");
            return;
        }

        // 同一场景的多个实例会共享 sub_resource，复制一份保证各自独立。
        hp = (global::HP)hp.Duplicate();
    }

    /// <summary>注入宿主与词条容器：角色宿主通常把自己同时当作容器传进来。</summary>
    public virtual void Setup(Node _owner, IModifierContainer _container)
    {
        owner = _owner;
        container = _container;
    }

    /// <summary>
    /// 受伤收口：先派发受伤前钩子（只通知），再跑 <see cref="IHurtCalculate"/> 管道，最后交给子类结算。
    /// 管道任一环返回 null 即取消本次受伤，此时本方法返回 null：不扣血、不派发 <see cref="IAfterHurt"/>、不结算击退。
    /// </summary>
    public HurtResult? Hurt(IHurt hurtInfo)
    {
        if (container is not null)
        {
            foreach (var beforeHurt in container.GetModifiers<IBeforeHurt>())
                beforeHurt.OnBeforeHurt(this, hurtInfo);

            IHurt? current = hurtInfo;
            foreach (var calculate in container.GetModifiers<IHurtCalculate>())
            {
                current = calculate.CalculateHurt(this, current);
                if (current is null)
                    return null;
            }

            hurtInfo = current;
        }

        return ApplyHurt(hurtInfo);
    }

    /// <summary>按受体类型校验并结算一次已经过管道计算的受伤载荷。</summary>
    protected abstract HurtResult ApplyHurt(IHurt hurtInfo);

    protected abstract void Die();
}
