/// <summary>
/// 受伤前钩子：在结算之前调用，只做通知与观察（读 <see cref="IHurt.HurtAmount"/> / <see cref="HealthManager.HP"/>）。
/// 不改写载荷、不取消受伤——减伤与取消走 <see cref="HurtCalculate"/> 管道，由 <see cref="HealthManager.Hurt"/> 执行。
/// </summary>
public abstract class BeforeHurt : Modifier
{
    public abstract void OnBeforeHurt(HealthManager healthManager, IHurt hurtInfo);
}
