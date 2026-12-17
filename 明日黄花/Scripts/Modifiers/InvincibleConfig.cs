[GlobalClass]
public partial class InvincibleConfig : ModifierConfig<HurtCalculate>
{
    public override HurtCalculate CreateModifier()
         => new Invincible();
}
