/// <summary>
/// 血量管理器基类：持有 <see cref="HP"/> 资源并结算受伤。
/// 场景里的 <c>sub_resource</c> 会被所有实例共用，因此这里复制一份，保证每个角色独立血量。
/// </summary>
[GlobalClass]
public abstract partial class HealthManager : Node
{
    [Export] HP? hp;

    Node? owner;

    protected Node HealthOwner => owner!;

    public HP HP => hp!;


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

    public virtual void Setup(Node _owner)
    {
        owner = _owner;
    }

    public abstract HurtResult Hurt(IHurt hurtInfo);

    protected abstract void Die();
}
