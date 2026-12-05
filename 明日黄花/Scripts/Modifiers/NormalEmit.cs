using Core.ComponentModel.Modifier;

public record NormalEmit : IEmit
{
	public uint? Sequence { get; set; }
	public void OnEmit(IBulletEmitInfo bulletEmitInfo, EmitInfo emitInfo)
	{
		var bulletNode = bulletEmitInfo.BulletPrefab.Instantiate();
		emitInfo.Parent.AddChild(bulletNode);
		if (emitInfo is PlayerEmitInfo playerEmitInfo)
		{
			if (bulletNode is RigidBody2D rigidBody)
			{
				var player = playerEmitInfo.Player;
				rigidBody.LinearVelocity = (int)player.Facing * Vector2.Right * bulletEmitInfo.Speed;
				rigidBody.GlobalPosition = player.GlobalPosition;
			}

			if (bulletNode is IModifierContainerNode node)
			{
				node.AddChild(playerEmitInfo.Player);
			}
		}
	}
}