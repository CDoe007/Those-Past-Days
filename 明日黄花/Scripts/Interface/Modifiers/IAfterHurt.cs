/// <summary>
/// 受伤后词条：在 <see cref="HealthManager.Hurt"/> 结算之后调用，可读实际伤害、是否致命与前后血量。
/// 参数是受伤方的 <see cref="HealthManager"/>（可读 <see cref="HealthManager.HP"/> / <see cref="HealthManager.HealthOwner"/>），
/// 与 <see cref="IBeforeHurt"/> 对齐，不要求宿主实现 <see cref="ICombatant"/>。
/// 受伤前被取消时不会派发；结算被拒绝时仍会派发，词条需自行检查 <see cref="HurtResult.IsHurtApplied"/>。
/// </summary>
public interface IAfterHurt : IModifier
{
    void OnAfterHurt(HealthManager healthManager, in HurtResult result);
}
