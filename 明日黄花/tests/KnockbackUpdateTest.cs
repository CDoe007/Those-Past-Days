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

    [TestCase]
    public void MultipleKnockbackAdds_OnlyHighestSpeedApplies_AndHighestCanSwitch()
    {
        var attributes = new AttributeSet();
        var velocity = attributes.AddValue(new KnockbackVelocity(Vector2.Zero));
        var host = new TestContainerNode();
        ((IModifierContainerNode)attributes).AddChild(host);

        var time = 0.0;
        var first = new KnockbackUpdate(
            _ => new Vector2((float)(100.0 - time * 100.0), 0.0f),
            _ => true);
        var second = new KnockbackUpdate(
            _ => new Vector2(0.0f, 60.0f),
            _ => true);

        host.ModifierContainer.AddModifier<CombatUpdate>(first);
        host.ModifierContainer.AddModifier<CombatUpdate>(second);

        // 两个击退同时存在时只共享一份规则。
        AssertThat(host.ModifierContainer.GetComponents<ModifierRule<ModifierCalculate<KnockbackVelocity>>>()
            .OfType<KnockbackAddHighestOnlyRule>().Count()).IsEqual(1);

        time = 0.0;
        TickActiveUpdates(host.ModifierContainer);
        // 100 > 60，只取第一份，不把第二份的 60 加进来。
        AssertThat(velocity.CurrentValue.Value.X).IsEqualApprox(100.0f, 0.001f);
        AssertThat(velocity.CurrentValue.Value.Y).IsEqualApprox(0.0f, 0.001f);

        time = 0.5;
        TickActiveUpdates(host.ModifierContainer);
        // 第一份衰减到 50 后，第二份 60 成为最高并生效。
        AssertThat(velocity.CurrentValue.Value.X).IsEqualApprox(0.0f, 0.001f);
        AssertThat(velocity.CurrentValue.Value.Y).IsEqualApprox(60.0f, 0.001f);
    }

    [TestCase]
    public void EqualKnockbackAdds_OnlyOneApplies_AndRuleDoesNotFilterOtherCalculators()
    {
        var attributes = new AttributeSet();
        var velocity = attributes.AddValue(new KnockbackVelocity(Vector2.Zero));
        var host = new TestContainerNode();
        ((IModifierContainerNode)attributes).AddChild(host);

        var first = new KnockbackUpdate(_ => new Vector2(100.0f, 0.0f), _ => true);
        var second = new KnockbackUpdate(_ => new Vector2(0.0f, 100.0f), _ => true);
        host.ModifierContainer.AddModifier<CombatUpdate>(first);
        host.ModifierContainer.AddModifier<CombatUpdate>(second);
        host.ModifierContainer.AddModifier<ModifierCalculate<KnockbackVelocity>>(new ConstantVelocityBonus(5.0f, 3.0f));

        TickActiveUpdates(host.ModifierContainer);

        // 两个 100 模长并列时只取先加入的一份；其它 calculate 仍照常叠加。
        AssertThat(velocity.CurrentValue.Value.X).IsEqualApprox(105.0f, 0.001f);
        AssertThat(velocity.CurrentValue.Value.Y).IsEqualApprox(3.0f, 0.001f);
    }

    [TestCase]
    public void ExpiringAllKnockbackAdds_RemovesSharedRule_ButKeepsOtherCalculators()
    {
        var attributes = new AttributeSet();
        var velocity = attributes.AddValue(new KnockbackVelocity(Vector2.Zero));
        var host = new TestContainerNode();
        ((IModifierContainerNode)attributes).AddChild(host);

        const double duration = 0.05;
        var first = new KnockbackUpdate(
            t => new Vector2((float)(100.0 * (1.0 - t / duration)), 0.0f),
            t => t < duration);
        var second = new KnockbackUpdate(_ => new Vector2(40.0f, 0.0f), t => t < duration);
        var bonus = new ConstantVelocityBonus(5.0f, 0.0f);

        host.ModifierContainer.AddModifier<ModifierCalculate<KnockbackVelocity>>(bonus);
        host.ModifierContainer.AddModifier<CombatUpdate>(first);
        host.ModifierContainer.AddModifier<CombatUpdate>(second);

        for (var frame = 0; frame < 10; frame++)
            TickActiveUpdates(host.ModifierContainer);

        AssertThat(host.ModifierContainer.GetComponents<CombatUpdate>().Count()).IsEqual(0);
        AssertThat(host.ModifierContainer.GetComponents<ModifierCalculate<KnockbackVelocity>>().OfType<KnockbackAdd>().Count()).IsEqual(0);
        AssertThat(host.ModifierContainer.GetComponents<ModifierRule<ModifierCalculate<KnockbackVelocity>>>().Count()).IsEqual(0);
        AssertThat(host.ModifierContainer.ContainsModifier(bonus)).IsTrue();
        AssertThat(velocity.CurrentValue.Value.X).IsEqualApprox(5.0f, 0.001f);
    }

    static void TickActiveUpdates(ModifierContainer container)
    {
        foreach (var active in ((IModifierContainer)container).GetModifiers<CombatUpdate>().ToArray())
            active.OnUpdate(null!, 0.01);
    }

    sealed class ConstantVelocityBonus(float x, float y) : ModifierCalculate<KnockbackVelocity>
    {
        public override KnockbackVelocity OnCalculate(KnockbackVelocity value)
            => new(value.Value + new Vector2(x, y));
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
