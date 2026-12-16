/// <summary>
/// 穿透次数账本：按词条的 <see cref="Modifier.Sequence"/> 分账，每个子弹各自持有一份。
/// </summary>
public sealed class PierceLedger
{
	public Dictionary<uint, int> Used { get; } = new();
}
