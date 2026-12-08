[GlobalClass]
public partial class InvincibleConfig : ModifierConfig<IHurtCalculate>
{
    protected override IHurtCalculate CreateModifier()
        => new Invincible(ModifierSequenceManager.GetSequence());
}
