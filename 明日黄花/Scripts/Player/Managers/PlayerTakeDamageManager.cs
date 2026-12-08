/// <summary>
/// 把「对玩家的伤害」翻译成受伤数值，并构造 <see cref="HurtInfoForPlayer"/>。
/// 类型必须成对：只接受 <see cref="DamageInfoForPlayer"/>，对敌人的伤害会被丢弃。
/// </summary>
[GlobalClass]
public partial class PlayerTakeDamageManager : TakeDamageManager
{
    protected override bool TryGetHurtAmount(IDamage damageInfo, out double amount)
    {
        if (damageInfo is DamageInfoForPlayer playerDamageInfo)
        {
            amount = playerDamageInfo.Amount;
            return true;
        }

        amount = 0;
        return false;
    }

    protected override IHurt CreateHurt(double amount) => new HurtInfoForPlayer(amount);
}
