/// <summary>
/// 把「对玩家的伤害」翻译成「玩家受到的伤害」。
/// <see cref="PlayerHealthManager"/> 只结算 <see cref="HurtInfoForPlayer"/>。
/// </summary>
[GlobalClass]
public partial class PlayerTakeDamageManager : TakeDamageManager
{
    public override DamageResult TakeDamage(IDamage damageInfo)
    {
        if (damageInfo is not DamageInfoForPlayer playerDamageInfo || HealthManager is null)
            return new DamageResult(false, damageInfo, null);

        IHurt hurtInfo = new HurtInfoForPlayer(playerDamageInfo.Amount);
        var hurtResult = HealthManager.Hurt(hurtInfo);
        return new DamageResult(hurtResult.IsHurtApplied, damageInfo, hurtResult);
    }
}
