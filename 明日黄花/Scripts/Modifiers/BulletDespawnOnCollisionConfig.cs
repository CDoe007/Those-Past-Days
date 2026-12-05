using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class BulletDespawnOnCollisionConfig : ModifierConfig<IBulletCollisionResponse>
{
	protected override IBulletCollisionResponse ModifierInit()
	{
		return new BulletDespawnOnCollision();
	}
}
