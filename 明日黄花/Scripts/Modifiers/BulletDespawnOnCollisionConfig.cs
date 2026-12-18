[GlobalClass]
public partial class BulletDespawnOnCollisionConfig : ModifierConfig<BulletCollisionResponse>
{
	public override BulletCollisionResponse CreateModifier()
	{
		return new BulletDespawnOnCollision();
	}

	public override void AddTo(ModifierContainer container)
	{
		base.AddTo(container);

		// 兼容规则随碰撞销毁词条一起装配：同容器（或被子弹继承）的 BulletPierce 生效期间，
		// 受击盒命中不让碰撞销毁抢在穿透之前结束子弹；规则自身会检查是否真的有可用穿透。
		container.AddModifier<ModifierRule<BulletCollisionResponse>>(new BulletPierceDespawnOnCollisionRule());
	}
}
