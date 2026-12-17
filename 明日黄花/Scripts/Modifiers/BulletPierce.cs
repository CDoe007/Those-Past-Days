/// <summary>
/// 穿透词条（比较侧）：读取命中计数词条写入的总命中数，与本词条配置的穿透次数比较；
/// 后续命中按比例衰减伤害，达到上限时在本次命中结算后销毁。
/// 次数耗尽时在本次命中结算后销毁，后续目标由宿主的 <see cref="IBullet.IsDespawning"/> 检查拦截。
/// </summary>
public class BulletPierce(int pierceCount, float damageDecayPerHit) : BulletHit
{
	readonly int pierceCount = Math.Max(1, pierceCount);
	readonly float damageDecayPerHit = Mathf.Clamp(damageDecayPerHit, 0f, 1f);

	public override string DisplayName => "穿透";

	public override string Description => $"最多命中 {pierceCount} 个目标，每次后续命中伤害衰减 {damageDecayPerHit * 100f:0.#}%。";

	public override void OnHit(IBullet bullet, Node target, ref DamageInfo damage)
	{
		if (!bullet.Attributes.TryGetValue<BulletHitCount>(out var hitCount))
			return;

		var count = hitCount.BaseValue.Count;
		if (count <= 0)
			return;

		// 第 1 次命中不衰减，第 n 次命中乘 (1 - damageDecayPerHit)^(n - 1)。
		damage = damage with
		{
			Amount = damage.Amount * Mathf.Pow(1f - damageDecayPerHit, count - 1),
		};

		// 本次命中仍要交付，从下一个目标开始由 IsDespawning 拦截。
		if (count >= pierceCount)
			bullet.Despawn(DespawnReason.Hit);
	}
}
