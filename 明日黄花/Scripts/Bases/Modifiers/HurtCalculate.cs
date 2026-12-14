/// <summary>
/// 受伤计算词条：由 <see cref="HealthManager.Hurt"/> 在受伤前钩子之后、扣血之前按顺序执行。
/// 与 <see cref="BeforeHurt"/> 的分工：前者只通知，本接口负责改写载荷。
/// 管道：上一环返回的载荷是下一环的输入；返回 null 表示取消本次受伤。
/// </summary>
public abstract class HurtCalculate : Modifier
{
    /// <param name="healthManager">受伤方的血量管理器。</param>
    /// <param name="hurtInfo">上一环产出的受伤载荷。</param>
    /// <returns>改写后的载荷；返回 null 取消本次受伤：不扣血、不派发 <see cref="AfterHurt"/>、不结算击退。</returns>
    public abstract IHurt? CalculateHurt(HealthManager healthManager, IHurt hurtInfo);
}
