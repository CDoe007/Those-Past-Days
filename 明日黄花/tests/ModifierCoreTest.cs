using System.Linq;
using Core.Modifier;
using GdUnit4;
using static GdUnit4.Assertions;

namespace ThosePastDays.Tests;

/// <summary>
/// gdUnit4 C# 冒烟测试：只依赖引擎无关的纯 C# 类型，用来验证测试工具链本身可用。
/// 由 gdUnit4 的 Godot 命令行运行器（GdUnitCmdTool.gd）发现并执行。
/// </summary>
[TestSuite]
public class ModifierCoreTest
{
    [TestCase]
    public void Sequence_IsNonZeroAndStrictlyIncreasing()
    {
        var first = ModifierSequenceManager.GetSequence();
        var second = ModifierSequenceManager.GetSequence();

        AssertThat(first != 0).IsTrue();
        AssertThat(second > first).IsTrue();
    }

    [TestCase]
    public void Modifier_ConstructorAssignsSequenceAutomatically()
    {
        // Sequence 由基类构造函数分配；场景 / 配置不再手工传序号。
        var modifier = new TestModifier();

        AssertThat(modifier.Sequence != 0).IsTrue();
    }

    [TestCase]
    public void Container_AddsQueryAndRemovesByStaticBucket()
    {
        using var container = new ModifierContainer();
        var modifier = new TestModifier();

        container.AddModifier<Modifier>(modifier);

        AssertThat(container.Count == 1).IsTrue();
        AssertThat(container.HasComponent<Modifier>()).IsTrue();
        AssertThat(container.GetComponents<Modifier>().Any(m => ReferenceEquals(m, modifier))).IsTrue();

        AssertThat(container.RemoveModifier<Modifier>(modifier)).IsTrue();
        AssertThat(container.Count == 0).IsTrue();
        AssertThat(container.HasComponent<Modifier>()).IsFalse();
    }

    [TestCase]
    public void Container_RejectsZeroSequence()
    {
        using var container = new ModifierContainer();
        var modifier = new TestModifier { Sequence = 0 };
        var rejected = false;

        // 正常构造的 Sequence 一定非零；这里用对象初始化器强行置 0，验证容器仍会拒绝。
        try
        {
            container.AddModifier<Modifier>(modifier);
        }
        catch (ArgumentOutOfRangeException)
        {
            rejected = true;
        }

        AssertThat(rejected).IsTrue();
    }

    [TestCase]
    public void Container_AppliesRuleWhenQueryingModifiers()
    {
        using var container = new ModifierContainer();
        var low = new TestModifier(-10);
        var high = new TestModifier(10);

        container.AddModifier<Modifier>(low);
        container.AddModifier<Modifier>(high);
        container.AddModifier<ModifierRule<Modifier>>(new ReverseRule());

        var modifiers = ((IModifierContainer)container).GetModifiers<Modifier>().ToArray();

        AssertThat(modifiers.Length == 2).IsTrue();
        AssertThat(ReferenceEquals(modifiers[0], high)).IsTrue();
        AssertThat(ReferenceEquals(modifiers[1], low)).IsTrue();
    }

    [TestCase]
    public void ContainerSet_MergesContainersAndDeduplicatesBySequence()
    {
        using var main = new ModifierContainer();
        using var child = new ModifierContainer();
        var shared = new TestModifier(10);
        var childOnly = new TestModifier(-10);

        main.AddModifier<Modifier>(shared);
        child.AddModifier<Modifier>(childOnly);
        child.AddModifier<Modifier>(shared);

        var set = new ModifierContainerSet(new List<IModifierContainer> { main, child });
        var merged = set.GetComponents<Modifier>().ToArray();

        // 同一个词条经两个容器可见时只产出一次，顺序仍按 Priority。
        AssertThat(merged.Length == 2).IsTrue();
        AssertThat(ReferenceEquals(merged[0], childOnly)).IsTrue();
        AssertThat(ReferenceEquals(merged[1], shared)).IsTrue();
    }

    [TestCase]
    public void Container_OrdersByPriorityThenSequence()
    {
        using var container = new ModifierContainer();
        var late = new TestModifier(10);
        var early = new TestModifier(-10);
        var middleA = new TestModifier();
        var middleB = new TestModifier();

        // 故意乱序加入，验证排序由 Priority -> Sequence 决定，而不是注入顺序。
        container.AddModifier<Modifier>(late);
        container.AddModifier<Modifier>(middleB);
        container.AddModifier<Modifier>(early);
        container.AddModifier<Modifier>(middleA);

        var ordered = container.GetComponents<Modifier>().ToArray();

        AssertThat(ordered.Length == 4).IsTrue();
        AssertThat(ReferenceEquals(ordered[0], early)).IsTrue();
        AssertThat(ReferenceEquals(ordered[1], middleA)).IsTrue();
        AssertThat(ReferenceEquals(ordered[2], middleB)).IsTrue();
        AssertThat(ReferenceEquals(ordered[3], late)).IsTrue();
    }

    sealed class TestModifier(int PriorityValue = 0) : Modifier
    {
        public override int Priority => PriorityValue;
    }

    sealed class ReverseRule : ModifierRule<Modifier>
    {
        public override IEnumerable<Modifier> GetRelatedModifiers(
            IEnumerable<Modifier> modifiers,
            IModifierContainer container)
            => modifiers.Reverse();
    }
}
