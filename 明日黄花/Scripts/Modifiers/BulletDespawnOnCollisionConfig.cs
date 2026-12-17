[GlobalClass]
public partial class BulletDespawnOnCollisionConfig : ModifierConfig<BulletCollisionResponse>
{
	public override BulletCollisionResponse CreateModifier()
	{
		return new BulletDespawnOnCollision();
	}
}
