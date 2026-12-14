[GlobalClass]
public partial class BulletDespawnOnCollisionConfig : ModifierConfig<BulletCollisionResponse>
{
	protected override BulletCollisionResponse CreateModifier()
	{
		return new BulletDespawnOnCollision();
	}
}
