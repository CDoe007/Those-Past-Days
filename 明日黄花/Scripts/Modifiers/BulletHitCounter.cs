/// <summary>
/// 子弹命中计数词条：每次命中把子弹黑板上的命中目标数加一，只负责计数，
/// 不读取穿透上限，也不决定伤害衰减或销毁。
/// </summary>
public class BulletHitCounter : BulletHit
{
	// 比较词条依赖本次命中已计入的计数：同一命中先计数、后比较。
	public override int Priority => -1;

	public override string DisplayName => "命中计数";

	public override string Description => "每次命中使子弹的命中次数加一，供穿透等比较类词条读取。";

	public override void OnHit(IBullet bullet, Node target, ref DamageInfo damage)
	{
		var attributes = bullet.Attributes;
		var hitCount = attributes.GetOrAddValue(new BulletHitCount(0));
		hitCount.BaseValue = new BulletHitCount(hitCount.BaseValue.Count + 1);
	}
}
