using System.Threading.Tasks;
using Core.AttributeSet;

/// <summary>
/// 击退管理器基类：把命中带来的击退信息包成一次 <see cref="KnockbackImpulse"/>，
/// 通过临时挂载的 <see cref="KnockbackAdd"/> 叠加到宿主的 <see cref="KnockbackVelocity"/> 黑板。
/// 管理器只负责造冲量与挂词条；Task 由具体子类在 <see cref="ApplyKnockback"/> 里创建，到点摘除。
/// 衰减由冲量按「创建时间 → 当前时间」动态计算，管理器不再逐帧写速度。
/// </summary>
[GlobalClass]
public abstract partial class KnockbackManager : Node
{
    public abstract KnockbackResult ApplyKnockback(ref IKnockback knockInfo);

    /// <summary>取宿主的击退速度属性（没有就建）。</summary>
    protected static AttributeInfo<KnockbackVelocity> GetKnockbackAttribute(ICombatant host)
        => host.Attributes.GetOrAddValue(new KnockbackVelocity(Vector2.Zero));

    /// <summary>把一次击退作为临时词条挂到属性计算链上，返回挂上的词条，供调用方起 Task 定时摘除。</summary>
    protected static KnockbackAdd AddImpulse(AttributeInfo<KnockbackVelocity> attribute, KnockbackImpulse impulse)
    {
        var add = new KnockbackAdd(ModifierSequenceManager.GetSequence(), impulse);
        attribute.AddModifierCalculate(add);
        return add;
    }

    /// <summary>等击退窗口结束再回到主线程摘词条（Godot 的同步上下文会把续体排在主线程）。</summary>
    protected static async Task RemoveAfterDelayAsync(
        AttributeInfo<KnockbackVelocity> attribute,
        KnockbackAdd add,
        double seconds)
    {
        await Task.Delay(TimeSpan.FromSeconds(Math.Max(0.0, seconds)));

        // 宿主可能已经死亡 / 容器已释放；Remove 对不存在的词条返回 false，不需要额外判空。
        attribute.RemoveModifierCalculate(add);
    }
}
