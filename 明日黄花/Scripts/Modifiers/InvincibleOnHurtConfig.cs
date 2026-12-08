[GlobalClass]
public partial class InvincibleOnHurtConfig : ModifierConfig<IAfterHurt>
{
    [Export] float invincibilitySeconds = 1.0f;

    protected override IAfterHurt CreateModifier()
        => new InvincibleOnHurt(ModifierSequenceManager.GetSequence(), invincibilitySeconds);
}
