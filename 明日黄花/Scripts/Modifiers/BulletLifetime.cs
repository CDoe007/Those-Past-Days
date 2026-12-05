using Core.ComponentModel.Modifier;

/// <summary>
/// 子弹发射后经过设定时间自动消失。
/// </summary>
public class BulletLifetime(float lifetimeSeconds) : IBulletUpdate
{
	public uint? Sequence { get; set; }

	double elapsed;

	public float LifetimeSeconds => lifetimeSeconds;

	// 重复激活时重新计时，避免沿用上一次的生命周期。
	public void OnActive() => elapsed = 0;

	public void OnUpdate(IBullet bullet, double delta)
	{
		elapsed += delta;
		if (elapsed < lifetimeSeconds)
			return;

		if (bullet is Node node && !node.IsQueuedForDeletion())
			node.QueueFree();
	}
}
