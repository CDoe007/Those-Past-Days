public class NormalEmit(float spreadAngleDegrees = 60f) : Emit
{
	public override void OnEmit(BulletEmitInfo bulletEmitInfo, EmitInfo emitInfo)
	{
		var prefab = bulletEmitInfo.BulletPrefab;
		if (prefab is null)
		{
			GD.PushError($"{nameof(NormalEmit)}：未配置子弹预制体。");
			return;
		}

		var bulletCount = Math.Max(emitInfo.BulletCount, 0);
		if (bulletCount == 0)
			return;

		var startAngle = bulletCount > 1 ? -spreadAngleDegrees / 2 : 0;
		var angleStep = bulletCount > 1 ? spreadAngleDegrees / (bulletCount - 1) : 0;

		for (var i = 0; i < bulletCount; i++)
		{
			var angle = Mathf.DegToRad(startAngle + angleStep * i);
			SpawnBullet(prefab, bulletEmitInfo, emitInfo, emitInfo.Speed.Rotated(angle));
		}
	}

	void SpawnBullet(PackedScene prefab, BulletEmitInfo bulletEmitInfo, EmitInfo emitInfo, Vector2 speed)
	{
		var bullet = prefab.Instantiate<IBullet>();

		bullet.Velocity = speed * bulletEmitInfo.SpeedScale;

		if (bullet is IModifierContainerNode node)
			foreach (var container in emitInfo.InheritedContainers)
			{
				if (node.ModifierContainerSet.GetModifierContainers().Contains(container))
					continue;

				node.ModifierContainerSet.AddModifierContainer(container);
			}

		emitInfo.Parent.AddChild((Node)bullet);
		bullet.GlobalPosition = emitInfo.Position;
	}
}
