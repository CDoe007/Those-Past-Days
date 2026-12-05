using Core.ComponentModel.Modifier;

/// <summary>
/// 子弹碰到其他物体（如墙体）后立刻消失。
/// </summary>
public class BulletDespawnOnCollision : IBulletCollisionResponse
{
	public uint? Sequence { get; set; }

	public void OnCollisionEntered(IBullet bullet, Node node)
	{
		if (bullet is Node bulletNode && !bulletNode.IsQueuedForDeletion())
			bulletNode.QueueFree();
	}

	public void OnCollisionExited(IBullet bullet, Node node)
	{
	}

	public void OnCollisionUpdate(IBullet bullet, Node node, double delta)
	{
	}
}
