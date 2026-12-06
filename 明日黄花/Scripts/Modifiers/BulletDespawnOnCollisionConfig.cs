using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class BulletDespawnOnCollisionConfig : ModifierConfig<IBulletCollisionResponse>
{
	protected override IBulletCollisionResponse CreateModifier()
	{
		return new BulletDespawnOnCollision(ModifierSequenceManager.GetSequence());
	}
}
