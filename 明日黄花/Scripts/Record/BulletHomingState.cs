/// <summary>
/// 追踪词条写在子弹黑板上的单发状态：当前锁定的敌人，以及距离下次索敌的剩余秒数。
/// 状态跟随子弹而非词条实例，因此同一份词条挂在玩家容器上被多发子弹共享时也互不干扰。
/// </summary>
public readonly record struct BulletHomingState(Node2D? Target, double RefreshRemainingSeconds);
