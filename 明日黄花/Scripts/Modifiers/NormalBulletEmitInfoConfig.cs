[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<BulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	[Export] float speedScale = 1f;
	public override BulletEmitInfo CreateModifier()
	{
		return new NormalBulletEmitInfo(bulletPrefab!, speedScale);
	}
}
