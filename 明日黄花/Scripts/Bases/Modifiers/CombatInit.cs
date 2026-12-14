/// <summary>
/// 战斗单位初始化词条：在宿主 <c>_Ready</c> 末尾、场景词条注入之后调用一次。
/// 与 <see cref="BulletInit"/> 对称，用于出生时的一次性配置。
/// </summary>
public abstract class CombatInit : Modifier
{
    public abstract void OnInit(ICombatant self);
}
