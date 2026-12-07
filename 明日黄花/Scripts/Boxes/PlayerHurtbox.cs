/// <summary>
/// 玩家的受击盒：把宿主位置暴露给发送方，命中信息由 <see cref="Player"/> 解析并分派。
/// </summary>
[GlobalClass]
public partial class PlayerHurtbox : Hurtbox
{
    Player? player;
    public Player Player => player!;
    public virtual void Setup(Player _player)
    {
        base.Setup(_player, _player);
        player = _player;
    }
}
