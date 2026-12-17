[GlobalClass]
public partial class BulletElapsedTimeTimerConfig : ModifierConfig<BulletUpdate>
{
	protected override BulletUpdate CreateModifier()
	{
		return new BulletElapsedTimeTimer();
	}
}
