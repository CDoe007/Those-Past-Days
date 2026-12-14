using System.Threading.Tasks;
using Core.AttributeSet;

/// <summary>
/// 击退管理器基类：保存宿主引用，由具体子类把击退请求转成临时的 <see cref="KnockbackUpdate"/>
/// 逐帧词条。词条每帧把衰减后的速度写入 <see cref="KnockbackAdd"/>，窗口结束后自行摘除两者。
/// </summary>
[GlobalClass]
public abstract partial class KnockbackManager : Node
{
    ICombatant? combatant;
    public ICombatant Combatant => combatant!;
    public virtual void Setup(ICombatant _combatant)
    {
        combatant = _combatant;
    }
    public abstract KnockbackResult ApplyKnockback(ref IKnockback knockInfo);
}
