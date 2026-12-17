[GlobalClass]
public partial class BulletSplitConfig : ModifierConfig<BulletCollisionResponse>
{
	[Export] int count = 3;
	[Export] ModifierConfigBase emit = null!;
	[Export] ModifierConfigBase bulletEmitInfo = null!;

	public override BulletCollisionResponse CreateModifier()
	{
		return new BulletSplit(count, ((ModifierConfig<Emit>)emit).CreateModifier(), ((ModifierConfig<BulletEmitInfo>)bulletEmitInfo).CreateModifier());
	}
}
