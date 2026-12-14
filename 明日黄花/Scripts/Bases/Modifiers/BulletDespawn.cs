/// <summary>
/// 子弹销毁词条：超时、命中耗尽、主动销毁都会走到。
/// 所有「消失时才发生」的效果（爆裂、残弹、计数）都挂这里。
/// </summary>
public abstract class BulletDespawn : Modifier
{
    public abstract void OnDespawn(IBullet bullet, DespawnReason reason);
}
