/// <summary>
/// 穿透与 <see cref="BulletDespawnOnCollision"/> 的兼容规则。
/// 同时具备可用的穿透（<see cref="BulletPierce"/> + <see cref="BulletHitCounter"/>）时，
/// 受击盒命中不再执行 <see cref="BulletDespawnOnCollision"/>，由 <see cref="BulletPierce"/> 在允许的命中次数用尽后销毁；
/// 墙体等非受击盒碰撞仍保留碰撞销毁。
/// </summary>
public class BulletPierceDespawnOnCollisionRule : ModifierRule<BulletCollisionResponse>
{
	public override string DisplayName => "穿透优先于碰撞销毁";

	public override string Description => "受击盒命中时若穿透词条可用，跳过碰撞销毁；墙体碰撞仍按原词条销毁。";

	// 不带碰撞上下文（例如墙体碰撞或普通查询）时不做任何过滤。
	public override IEnumerable<BulletCollisionResponse> GetRelatedModifiers(
		IEnumerable<BulletCollisionResponse> modifiers,
		IModifierContainer container)
		=> modifiers;

	public override IEnumerable<BulletCollisionResponse> GetRelatedModifiers(
		IEnumerable<BulletCollisionResponse> modifiers,
		IModifierContainer container,
		object? context)
	{
		if (context is not BulletCollisionContext { IsHurtboxHit: true } || !HasEffectivePierce(container))
			return modifiers;

		return modifiers.Where(modifier => modifier is not BulletDespawnOnCollision);
	}

	static bool HasEffectivePierce(IModifierContainer container)
	{
		var hits = container.GetComponents<BulletHit>().ToArray();
		return hits.Any(hit => hit is BulletPierce) && hits.Any(hit => hit is BulletHitCounter);
	}
}
