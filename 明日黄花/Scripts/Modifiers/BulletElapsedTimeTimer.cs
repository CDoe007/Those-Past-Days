/// <summary>
/// 子弹存续时间计时词条：每帧把 delta 累加进子弹黑板，只负责累计已存续时间，
/// 不读取寿命上限，也不决定何时销毁。
/// </summary>
public class BulletElapsedTimeTimer : BulletUpdate
{
	// 比较词条依赖本帧累加后的时间：同一帧先计时、后比较。
	public override int Priority => -1;

	public override void OnUpdate(IBullet bullet, double delta)
	{
		var attributes = bullet.Attributes;
		var elapsed = attributes.GetOrAddValue(new BulletElapsedTime(0));
		elapsed.BaseValue = new BulletElapsedTime(elapsed.BaseValue.Seconds + delta);
	}
}
