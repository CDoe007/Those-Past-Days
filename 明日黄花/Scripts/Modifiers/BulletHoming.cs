/// <summary>
/// 追踪词条：周期查询距离子弹最近的敌人，逐帧把速度方向朝目标旋转，
/// 每帧转角不超过最大转向速度乘以 delta；只旋转方向，保持当前速度大小不变。
/// </summary>
public class BulletHoming : BulletUpdate
{
	public const double TargetRefreshIntervalSeconds = 0.2d;

	const double RefreshTimerEpsilon = 1e-6d;

	readonly float turnRateDegreesPerSecond;
	readonly float lockRadius;
	readonly float lockRadiusSquared;

	public BulletHoming(float turnRate, float lockRadius)
	{
		turnRateDegreesPerSecond = float.IsNaN(turnRate) ? 0f : Math.Max(0f, turnRate);
		this.lockRadius = float.IsNaN(lockRadius) ? 0f : Math.Max(0f, lockRadius);
		lockRadiusSquared = this.lockRadius * this.lockRadius;
	}

	public override string DisplayName => "追踪";

	public override string Description =>
		$"每 {TargetRefreshIntervalSeconds:0.#} 秒锁定 {lockRadius:0.#} 范围内的最近敌人，以至多 {turnRateDegreesPerSecond:0.#}°/秒转向，不改变弹速。";

	public override void OnUpdate(IBullet bullet, double delta)
	{
		if (bullet.IsDespawning)
			return;

		var velocity = bullet.Velocity;
		if (velocity.IsZeroApprox() || !float.IsFinite(velocity.X) || !float.IsFinite(velocity.Y))
			return;
		var stateInfo = bullet.Attributes.GetOrAddValue(new BulletHomingState(null, 0d));
		var state = stateInfo.BaseValue;

		// 到期才查询注册表；没有目标时也保持当前冷却，避免无敌人时每帧检索。
		state = state with { RefreshRemainingSeconds = state.RefreshRemainingSeconds - delta };
		if (state.RefreshRemainingSeconds <= RefreshTimerEpsilon)
		{
			state = state with { RefreshRemainingSeconds = TargetRefreshIntervalSeconds };
			state = EnemyRegistry.TryGetNearest(bullet.GlobalPosition, lockRadius, out var nearest)
				? state with { Target = nearest }
				: state with { Target = null };
		}

		// 目标死亡、被释放或飞出锁定半径时立即放弃，保持直线直到下一次刷新。
		var target = state.Target;
		if (target is not null &&
			(!GodotObject.IsInstanceValid(target) ||
				target.IsQueuedForDeletion() ||
				bullet.GlobalPosition.DistanceSquaredTo(target.GlobalPosition) > lockRadiusSquared))
		{
			state = state with { Target = null };
			target = null;
		}

		stateInfo.BaseValue = state;

		if (target is null || delta <= 0d)
			return;

		var toTarget = target.GlobalPosition - bullet.GlobalPosition;
		if (toTarget.IsZeroApprox())
			return;

		var speed = velocity.Length();
		var currentDirection = velocity / speed;
		var desiredDirection = toTarget / toTarget.Length();
		var angleToTarget = Mathf.Atan2(
			currentDirection.X * desiredDirection.Y - currentDirection.Y * desiredDirection.X,
			currentDirection.Dot(desiredDirection));
		var maxTurnRadians = Mathf.DegToRad(turnRateDegreesPerSecond) * (float)delta;
		var turnRadians = Mathf.Clamp(angleToTarget, -maxTurnRadians, maxTurnRadians);
		if (turnRadians == 0f)
			return;

		// 用原速度和旋转后的方向重建速度向量，确保只改变方向、不改变速度大小。
		bullet.Velocity = currentDirection.Rotated(turnRadians) * speed;
	}
}
