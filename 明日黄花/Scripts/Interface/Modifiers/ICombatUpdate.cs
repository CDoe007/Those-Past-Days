/// <summary>
/// 战斗单位逐物理帧词条：在宿主自身逻辑之后、最终移动之前调用，可改写 <see cref="ICombatant.Speed"/>。
/// 与 <see cref="IBulletUpdate"/> 对称，用于计时、持续位移、光环等效果。
/// </summary>
public interface ICombatUpdate : IModifier
{
    void OnUpdate(ICombatant self, double delta);
}
