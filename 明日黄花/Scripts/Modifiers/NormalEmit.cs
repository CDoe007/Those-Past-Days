public record NormalEmit(IBullet Bullet, Node Parent) : IEmit
{
	public uint? Sequence { get; set; }
	public void OnEmit()
	{
		var bulletNode = Bullet.BulletPrefab.Instantiate();
		Parent.AddChild(bulletNode);
	}
}