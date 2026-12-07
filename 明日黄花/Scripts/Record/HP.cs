/// <summary>
/// 角色血量资源。场景里的 <c>sub_resource</c> 会被同一场景的所有实例共用，
/// 因此 <see cref="HealthManager"/> 在 <c>_Ready</c> 里会复制一份，保证每个角色独立血量。
/// </summary>
[GlobalClass]
public partial class HP : Resource
{
    [Export]
    public double MaxHP { get; set; } = 100;

    [Export]
    public double CurrentHP
    {
        get => field;
        set => field = Mathf.Clamp(value, 0, MaxHP);
    }
}
