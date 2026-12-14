[GlobalClass]
public partial class InvincibleOnHurtConfig : ModifierConfig<AfterHurt>
{
    [Export] float invincibilitySeconds = 1.0f;

    protected override AfterHurt CreateModifier()
        => new InvincibleOnHurt(invincibilitySeconds);
}
