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
    public void Container_AddsQueryAndRemovesByStaticBucket()
    {
        using var container = new ModifierContainer();
        var modifier = new TestModifier(ModifierSequenceManager.GetSequence());

        container.AddModifier<IModifier>(modifier);

        AssertThat(container.Count == 1).IsTrue();
        AssertThat(container.HasComponent<IModifier>()).IsTrue();
        AssertThat(container.GetComponents<IModifier>().Any(m => ReferenceEquals(m, modifier))).IsTrue();

        AssertThat(container.RemoveModifier<IModifier>(modifier)).IsTrue();
        AssertThat(container.Count == 0).IsTrue();
        AssertThat(container.HasComponent<IModifier>()).IsFalse();
    }

    [TestCase]
    public void Container_RejectsZeroSequence()
    {
        using var container = new ModifierContainer();

        // Sequence 必须由 ModifierSequenceManager 生成；0 会在加入时抛 ArgumentOutOfRangeException。
        AssertThrown(() => container.AddModifier<IModifier>(new TestModifier(0)));
    }

    [TestCase]
    public void Container_OrdersByPriorityThenSequence()
    {
        using var container = new ModifierContainer();
        var late = new TestModifier(ModifierSequenceManager.GetSequence(), 10);
        var early = new TestModifier(ModifierSequenceManager.GetSequence(), -10);
        var middleA = new TestModifier(ModifierSequenceManager.GetSequence());
        var middleB = new TestModifier(ModifierSequenceManager.GetSequence());

        // 故意乱序加入，验证排序由 Priority -> Sequence 决定，而不是注入顺序。
        container.AddModifier<IModifier>(late);
        container.AddModifier<IModifier>(middleB);
        container.AddModifier<IModifier>(early);
        container.AddModifier<IModifier>(middleA);

        var ordered = container.GetComponents<IModifier>().ToArray();

        AssertThat(ordered.Length == 4).IsTrue();
        AssertThat(ReferenceEquals(ordered[0], early)).IsTrue();
        AssertThat(ReferenceEquals(ordered[1], middleA)).IsTrue();
        AssertThat(ReferenceEquals(ordered[2], middleB)).IsTrue();
        AssertThat(ReferenceEquals(ordered[3], late)).IsTrue();
    }

    sealed record TestModifier(uint Sequence, int PriorityValue = 0) : IModifier
    {
        public int Priority => PriorityValue;
    }
}
