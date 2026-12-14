/// <summary>
/// 战斗单位死亡词条：宿主结算致命伤后、释放节点前调用一次。
/// 适合死亡爆裂、掉落、召唤等「消失时才发生」的效果；不要在死亡后继续依赖宿主的物理状态。
/// </summary>
public abstract class CombatDeath : Modifier
{
    public abstract void OnDeath(ICombatant self);
}
