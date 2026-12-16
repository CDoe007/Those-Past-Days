[GlobalClass]
public partial class BulletSplitConfig : ModifierConfig<BulletCollisionResponse>
{
	[Export] PackedScene? splitBulletPrefab;
	[Export] int count = 3;
	[Export] float spreadAngleDegrees = 60f;
	[Export] float speedScale = 1f;
	[Export] bool despawnOnSplit = true;

	protected override BulletCollisionResponse CreateModifier()
	{
		// 数量由 BulletSplit 透传给 EmitInfo；扇形角度属于 Emit 的形状配置。
		return new BulletSplit(splitBulletPrefab, count, speedScale, despawnOnSplit, new NormalEmit(spreadAngleDegrees));
	}
}
