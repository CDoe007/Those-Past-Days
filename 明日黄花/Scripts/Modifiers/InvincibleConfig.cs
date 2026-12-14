[GlobalClass]
public partial class InvincibleConfig : ModifierConfig<HurtCalculate>
{
    protected override HurtCalculate CreateModifier()
        => new Invincible();
}
