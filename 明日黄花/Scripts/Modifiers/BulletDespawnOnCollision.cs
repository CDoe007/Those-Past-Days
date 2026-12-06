using Core.ComponentModel.Modifier;

/// <summary>
/// 子弹碰到其他物体（如墙体）后立刻消失。
/// </summary>
public record BulletDespawnOnCollision(uint Sequence) : IBulletCollisionResponse
{
	public void OnCollisionEntered(IBullet bullet, Node node)
	{
		if (bullet is Node bulletNode && !bulletNode.IsQueuedForDeletion())
			bulletNode.QueueFree();
	}
}
