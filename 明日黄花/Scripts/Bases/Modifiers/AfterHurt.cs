public abstract class AfterHurt : Modifier
{
    public abstract void OnAfterHurt(HealthManager healthManager, in HurtResult result);
}
