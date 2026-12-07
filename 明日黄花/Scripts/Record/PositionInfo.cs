/// <summary>
/// 受击方在世界坐标中的位置，供发送方计算击退方向。
/// </summary>
public readonly record struct PositionInfo(float X, float Y) : IHitReceiverInfo;
