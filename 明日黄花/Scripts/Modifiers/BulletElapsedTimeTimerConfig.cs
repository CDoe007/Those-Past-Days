[GlobalClass]
public partial class BulletElapsedTimeTimerConfig : ModifierConfig<BulletUpdate>
{
	public override BulletUpdate CreateModifier()
	{
		return new BulletElapsedTimeTimer();
	}
}
