/// <summary>
/// 子弹寿命比较词条：读取计时词条写入的存在时间，与本词条配置的寿命比较，
/// 达到上限后以 <see cref="DespawnReason.Lifetime"/> 销毁。
/// </summary>
public record BulletLifetimeCompare(uint Sequence, float LifetimeSeconds) : IBulletUpdate
{
	public void OnUpdate(IBullet bullet, double delta)
	{
		if (!bullet.Attributes.TryGetValue<BulletElapsedTime>(out var elapsed))
			return;

		if (elapsed.BaseValue.Seconds < LifetimeSeconds)
			return;

		bullet.Despawn(DespawnReason.Lifetime);
	}
}
