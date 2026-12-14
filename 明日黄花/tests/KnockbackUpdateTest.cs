using Core.AttributeSet;
using Core.Modifier;
using GdUnit4;
using static GdUnit4.Assertions;

#pragma warning disable GdUnit0501 // 只用到纯托管结构体 Vector2，不依赖 Godot 运行时。

namespace ThosePastDays.Tests;

/// <summary>
/// 击退逐帧词条（CombatUpdate）在到期时的生命周期回归测试：
/// 自身与挂到属性链上的 KnockbackAdd 都必须被移除，避免容器残留和速度泄漏。
/// </summary>
[TestSuite]
public class KnockbackUpdateTest
{
    [TestCase]
    public void ExpiringKnockback_RemovesUpdateAndCalculate_AndClearsVelocity()
    {
        var attributes = new AttributeSet();
        var velocity = attributes.AddValue(new KnockbackVelocity(Vector2.Zero));
        var host = new TestContainerNode();
        ((IModifierContainerNode)attributes).AddChild(host);

        var duration = 0.05;
        var update = new KnockbackUpdate(
            t => new Vector2((float)(100.0 * (1.0 - t / duration)), 0.0f),
            t => t < duration);
        host.ModifierContainer.AddModifier<CombatUpdate>(update);

        // 模拟宿主逐物理帧派发：先快照再遍历，允许 OnUpdate 里移除自身。
        for (var frame = 0; frame < 10; frame++)
        {
            foreach (var active in ((IModifierContainer)host.ModifierContainer).GetModifiers<CombatUpdate>().ToArray())
                active.OnUpdate(null!, 0.02);
        }

        AssertThat(host.ModifierContainer.Count).IsEqual(0);
        AssertThat(host.ModifierContainer.HasComponent<ModifierCalculate<KnockbackVelocity>>()).IsFalse();
        AssertThat(velocity.CurrentValue.Value.X).IsEqualApprox(0.0f, 0.0001f);
        AssertThat(update.ElapsedSeconds).IsEqual(0.0);
    }

    [TestCase]
    public void ClearModifiers_WithKnockbackUpdate_RemovesNestedCalculate()
    {
        var host = new TestContainerNode();
        var update = new KnockbackUpdate(
            t => new Vector2(10.0f, 0.0f),
            t => t < 1.0);
        host.ModifierContainer.AddModifier<CombatUpdate>(update);

        host.ModifierContainer.ClearModifiers();

        AssertThat(host.ModifierContainer.Count).IsEqual(0);
        AssertThat(host.ModifierContainer.HasComponent<CombatUpdate>()).IsFalse();
        AssertThat(host.ModifierContainer.HasComponent<ModifierCalculate<KnockbackVelocity>>()).IsFalse();
    }

    private sealed class TestContainerNode : IModifierContainerNode
    {
        public ModifierContainer ModifierContainer { get; } = new();

        public ModifierContainerSet ModifierContainerSet { get; }

        public TestContainerNode()
        {
            ModifierContainerSet = new ModifierContainerSet(ModifierContainer);
        }
    }
}
