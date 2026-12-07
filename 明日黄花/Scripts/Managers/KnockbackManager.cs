/// <summary>
/// 击退管理器基类：把命中带来的击退信息施加到宿主角色上。
/// </summary>
[GlobalClass]
public abstract partial class KnockbackManager : Node
{
    public abstract KnockbackResult ApplyKnockback(ref IKnockback knockInfo);
}
