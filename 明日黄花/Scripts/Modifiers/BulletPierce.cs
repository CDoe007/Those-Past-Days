/// <summary>
/// 穿透词条：按子弹黑板的账本限制总命中数，并让每次后续命中按比例衰减伤害。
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
		var attributes = bullet.Attributes;
		if (!attributes.TryGetValue<PierceLedger>(out var ledger))
			ledger = attributes.AddValue(new PierceLedger());

		var used = ledger.BaseValue.Used.GetValueOrDefault(Sequence);
		if (used >= pierceCount)
			return;

		damage = damage with
		{
			Amount = damage.Amount * Mathf.Pow(1f - damageDecayPerHit, used),
		};

		used++;
		ledger.BaseValue.Used[Sequence] = used;

		// 本次命中仍要交付，从下一个目标开始由 IsDespawning 拦截。
		if (used >= pierceCount)
			bullet.Despawn(DespawnReason.Hit);
	}
}
