[GlobalClass]
public partial class HurtFlashConfig : ModifierConfig<IAfterHurt>
{
	[Export] Color flashColor = new(1.0f, 0.45f, 0.45f);
	[Export] float flashSeconds = 0.04f;
	[Export] float restoreSeconds = 0.10f;

	protected override IAfterHurt CreateModifier()
		=> new HurtFlash(ModifierSequenceManager.GetSequence(), flashColor, flashSeconds, restoreSeconds);
}
