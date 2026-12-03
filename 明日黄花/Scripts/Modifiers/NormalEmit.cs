public record NormalEmit : IEmit
{
	public uint? Sequence { get; set; }
	public void OnEmit(IBulletEmitInfo bulletEmitInfo, Node parent)
	{
		var bulletNode = bulletEmitInfo.BulletPrefab.Instantiate();
		parent.AddChild(bulletNode);
	}
}