/// <summary>
/// 子弹碰到其他物体（如墙体）后立刻消失。
/// </summary>
public record BulletDespawnOnCollision(uint Sequence) : IBulletCollisionResponse
{
	public void OnCollisionEntered(IBullet bullet, Node self, Node node)
	{
		bullet.Despawn(DespawnReason.Manual);
	}
}
