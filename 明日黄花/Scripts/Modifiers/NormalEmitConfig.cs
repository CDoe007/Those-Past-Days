[GlobalClass]
public partial class NormalEmitConfig : ModifierConfig<IEmit>
{
	protected override IEmit CreateModifier()
	{
		return new NormalEmit(ModifierSequenceManager.GetSequence());
	}
}