using System.Threading.Tasks;
using Core.AttributeSet;

/// <summary>
/// 受击无敌词条：真正掉血后往宿主的 <see cref="Invincibility"/> 属性计算链上挂一个恒为真的
/// <see cref="InvincibleBuff"/>，再用 <see cref="Task"/> 定时摘掉它，恢复可受伤状态。
/// 判定本身由 <see cref="Invincible"/> 读取属性 <c>CurrentValue</c> 完成。
/// 被无敌取消的受伤不会派发 <see cref="IAfterHurt"/>，因此不会重复叠加。
/// </summary>
public record InvincibleOnHurt(uint Sequence, double Seconds) : IAfterHurt
{
    public string DisplayName => "受击无敌";

    public void OnAfterHurt(HealthManager healthManager, in HurtResult result)
    {
        if (!result.IsHurtApplied || result.AppliedHurt <= 0)
            return;

        if (healthManager.HealthOwner is not IAttributeHolder holder)
            return;

        var attribute = holder.Attributes.GetOrAddValue(new Invincibility(false));
        var buff = new InvincibleBuff(ModifierSequenceManager.GetSequence());

        attribute.AddModifierCalculate(buff);
        _ = RemoveAfterDelayAsync(attribute, buff, Seconds);
    }

    /// <summary>等到窗口结束再回到主线程摘掉词条（Godot 的同步上下文会把续体排在主线程）。</summary>
    static async Task RemoveAfterDelayAsync(AttributeInfo<Invincibility> attribute, InvincibleBuff buff, double seconds)
    {
        await Task.Delay(TimeSpan.FromSeconds(Math.Max(0.0, seconds)));

        // 宿主可能已经死亡 / 容器已释放；Remove 对不存在的词条返回 false，不需要额外判空。
        attribute.RemoveModifierCalculate(buff);
    }
}
