/// <summary>
/// 敌人的受击盒：把宿主位置暴露给发送方，命中信息由 <see cref="EnemyBase"/> 解析并分派。
/// </summary>
[GlobalClass]
public partial class EnemyHurtBox : HurtBox
{
    EnemyBase? enemy;
    public EnemyBase Enemy => enemy!;
    public virtual void Setup(EnemyBase _enemy)
    {
        base.Setup(_enemy);
        enemy = _enemy;
    }
}
