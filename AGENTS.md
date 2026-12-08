# Repository Guidelines

## Project Structure

用 Godot 4.7.2 .NET 版打开仓库中的 `明日黄花/project.godot`。以下路径均相对于 `明日黄花/`。

- `Scenes/Main.tscn` 是主场景。`Scenes/Player.tscn` 配置玩家状态和发射词条，并引用普通子弹场景 `Scenes/NormalBullet.tscn`。
- `Scripts/Player/` 包含玩家行为和状态机，普通子弹的宿主脚本位于 `Scripts/Player/Bullet/NormalBullet.cs`。
- `Scripts/Core/` 存放可复用的状态机、词条容器、属性和组件抽象。`Scripts/Interface/` 定义子弹、战斗单位及其词条的行为接口，`Scripts/Modifiers/` 存放具体词条与配置，`Scripts/Record/` 存放发射数据与命中/伤害/受伤/击退数据（`HP` 资源也在这里）。
- `Scripts/Boxes/` 存放命中盒与受击盒：`Hitbox` 是抽象基类，`Hurtbox` 是受击盒基类，具体节点为 `BulletHitbox`、`EnemyHitbox`、`PlayerHurtbox`、`EnemyHurtbox`。`Scripts/Managers/` 存放血量、受伤、击退管理器（抽象基类 + 玩家/敌人具体实现），`Scripts/Enemies/` 存放实现 `ICombatant` 的敌人基类 `EnemyBase`（`[Export] modsConfig` 挂敌人词条）。
- `Assets/Player/Movement/` 存放玩家移动动画资源。`addons/godot_ai/` 是 Godot 编辑器和运行时插件。

## Build, Run, and Test

从仓库根目录进入项目目录，再按需执行命令。

```powershell
Set-Location .\明日黄花
dotnet build .\明日黄花.csproj  # Compile the Godot C# project
godot --path .                  # Open/run the project in Godot
godot --headless --path . --editor --quit  # Import/check project in headless editor mode
```

Use a Godot 4.7.2 .NET-enabled installation and the .NET SDK required by the project (`net11.0`). No automated test suite is configured; verify gameplay changes in the editor, especially player movement, jumping, and state transitions.

外部 `dotnet build` 会重写 `.godot/mono/temp/bin`。如果 Godot 编辑器正开着，它可能无法卸载旧程序集，控制台会出现 `NET: Failed to unload assemblies` 或 `Giving up on assembly reloading`；此时 C# 脚本和全局类可能停留在旧版本。保存场景后**完全关闭并重新打开编辑器**，不要只使用 Reload Project。Godot 侧对应问题见 [issue #78513](https://github.com/godotengine/godot/issues/78513)。

## Coding Style and Naming

Follow the existing C# style: four-space indentation, braces on their own lines, `PascalCase` for types and public members, and `camelCase` for locals and private fields. Keep related player states in `Scripts/Player/StateMachine/States/`; put engine-independent reusable behavior under the matching `Scripts/Core/` area. Use descriptive file names matching their main type. Preserve Godot `.uid` sidecar files when moving or renaming scripts, and update scene references when changing node or resource paths. Match the surrounding language in comments; existing comments include Chinese.

### Godot C# 脚本类

- `[GlobalClass]` 的 C# 类名必须与文件名**完全一致（含大小写）**。例如文件名是 `Hitbox.cs`，类名就必须是 `class Hitbox`；`Hitbox.cs` 里写 `class HitBox`（或反过来）会让 Godot 的 `ScriptManagerBridge` 注册同一个类型两次，报 `An item with the same key has already been added. Key: Hitbox`，并导致全局类缺失、创建节点列表搜不到。
- 抽象类不会出现在“创建 Node”列表里，这是正常的。需要可实例化的命中盒时使用具体子类 `BulletHitbox` 或 `EnemyHitbox`，或新增一个非抽象、带 `[GlobalClass]` 的子类。
- `addons/rider-plugin/bin/windows` 下可能出现 `~rider-...TMP` 之类的隐藏临时文件，通常是编辑器加载 GDExtension/热重载留下的。先关闭编辑器再清理，不要提交这些文件。
- 修改 `[GlobalClass]` 类名或增删此类脚本后，除了 `dotnet build`，还要重启编辑器让全局类缓存重新生成；只刷新文件系统不够。

## Modifiers (词条)

词条实现应尽量与宿主解耦，尽可能在不同地方都能运行：例如同一套词条逻辑既能挂在 `Player` 上，也能挂在 `NormalBullet` 上。不要在词条内部假定宿主的具体类型或节点结构，优先通过 `IModifier`、`IModifierContainerNode`、`ICombatant`、`IBullet` 等通用接口获取所需信息，把宿主专属的行为留给宿主自己实现。

需要在编辑器中配置词条时，可参考 `BulletLifetimeTimerConfig.cs` 与 `BulletLifetimeCompareConfig.cs`，或敌人侧示例 `HurtFlash.cs` / `HurtFlashConfig.cs`：词条参数用 `[Export]` 暴露，在 `CreateModifier()` 里创建词条实例并传入 `ModifierSequenceManager.GetSequence()`。

命中类词条实现 `IBulletHit`（改写伤害、决定是否继续飞），销毁类词条实现 `IBulletDespawn`（超时、命中、主动销毁都会走到）。

战斗单位（敌人 / 玩家）的词条钩子：`ICombatInit`（初始化）、`ICombatUpdate`（逐物理帧）、`IDamageCalculate`（伤害计算管道，返回新 `IDamage`，返回 `null` 取消）、`IBeforeHurt`（受伤前通知，void）、`IHurtCalculate`（受伤计算管道，返回新 `IHurt`，返回 `null` 取消）、`IAfterHurt`（受伤后）、`ICombatDeath`（死亡）。`ICombatant` 是初始化 / 逐帧 / 死亡钩子的宿主抽象（`Speed` / `IsDead`，不暴露节点本身），`EnemyBase` 与 `Player` 都实现它；伤害 / 受伤链上的钩子只依赖 `HealthManager`，不要求宿主实现 `ICombatant`。无敌由 `Invincible`（`IHurtCalculate`，读 `Player.Attributes` 的 `Invincibility`）+ `InvincibleOnHurt`（`IAfterHurt`，用 `Task` 定时挂 / 摘恒真的 `InvincibleBuff`）实现，不再写死在 `PlayerHealthManager`。

## 战斗管线

命中到受伤的固定顺序（改这里必须同步 `策划案/词条设计.md`）：

1. 发送方：`NormalBullet.OnHitSend` 命中 `IHitReceiver` 时先按 `HashSet<ulong>` 去重，构造 `DamageInfo`，遍历 `IBulletHit` 改写伤害并决定去留，再把 `DamageInfoForEnemy` / `KnockbackInfoForEnemy` 装进 `ComponentContainer<IHitInfo>`；`EnemyHitbox` 同理发送 `*ForPlayer`。无命中词条时默认不穿透。
2. 子弹销毁统一走 `IBullet.Despawn(DespawnReason)`：先派发 `IBulletDespawn`，再 `QueueFree`。`BulletLifetimeCompare` / `BulletDespawnOnCollision` / `BulletSplit` 都调它，不要再直接 `QueueFree`。
3. 接收方：`Player` / `EnemyBase` 实现 `IHitReceiver`，解析 `ComponentContainer<IHitInfo>`：`ITakeDamage.TakeDamage` 是受伤入口（模板方法：`IDamageCalculate` 伤害管道 → 类型翻译 → `IBeforeHurt` 通知 → `IHurtCalculate` 管道 → `CreateHurt` 构造载荷 → `HealthManager.Hurt` 结算 → `IAfterHurt`），把 `DamageInfoForEnemy/Player` 翻译成受伤数值，用 `CreateHurt` 构造 `HurtInfoForEnemy/Player` 后交给 `HealthManager.Hurt`；`KnockbackManager` 把击退包成 `KnockbackImpulse`，临时挂 `KnockbackAdd` 到黑板并用 `Task` 定时摘除，写回 `KnockbackResult`。受击盒只负责把宿主的 receiver 暴露给发送方。
4. 伤害与受伤类型必须成对：对敌用 `*ForEnemy`、对玩家用 `*ForPlayer`，用错类型会被结算方静默丢弃。
5. 击退与运动速度分离：击退速度存在黑板 `KnockbackVelocity`（BaseValue 0，`KnockbackAdd` 临时叠加、`KnockbackImpulse` 按创建时间衰减，`ApplyKnockback` 里的 `Task` 定时摘除），宿主移动前读取加和、移动后减回。
6. `HealthManager` 在 `_Ready` 里复制 `HP` 资源，避免同场景多实例共用一份血量；无敌状态放在 `Player.Attributes` 的 `Invincibility`，`Invincible` 只读判定、`InvincibleOnHurt` 用 `Task` 定时挂 / 摘 `InvincibleBuff`，`PlayerHealthManager` 不再持有计时器。
7. 战斗单位生命周期钩子：`_Ready` 末尾派发 `ICombatInit`；`_PhysicsProcess` 在最终移动前派发 `ICombatUpdate`；致命伤时 `Die` 派发 `ICombatDeath`（`QueueFree` 前）。受伤被 `IHurtCalculate` 取消时，本次击退也一并跳过。

层号（`project.godot` 已命名）：8 PlayerHurt / 9 EnemyHurt / 10 PlayerHit / 11 EnemyHit，对应位值 128 / 256 / 512 / 1024。

## Communication

使用中文回复。

## Tests and Review

There are no repository-defined test or formatting commands. At minimum, build after C# changes and launch the relevant scene in Godot to check runtime behavior. For pull requests, describe the behavior changed, list validation performed, link related issues when applicable, and include screenshots or a short recording for visible scene/UI changes.

改动发射或子弹词条后，在 `Main.tscn` 中用玩家发射子弹，按改动范围检查发射方向、碰撞响应或超时消失。验证寿命时，朝空旷处发射，避免子弹提前碰撞。

改动战斗管线后，除 `dotnet build` 外至少验证三点：子弹命中 `Enemy` 会扣血、闪红、被击退并在约 10 发后死亡；`Enemy` 接触玩家会扣血并进入 1 秒无敌；朝空处射击时子弹仍按寿命消失。

改动战斗单位钩子后，额外确认 `Enemy.tscn` 的 `modsConfig` 能挂载词条、受击闪红只在实际掉血时触发，并检查敌人死亡/释放时控制台无词条生命周期报错。

## Commits

提交信息使用中文、保持简短，并沿用 Conventional Commit 风格前缀，例如 `feat: 新增子弹限时词条`、`fix: ...`、`refactor: ...`。每个提交保持单一目的。

提交前必须交由人工审核：先说明改动内容并给出拟用的提交信息，确认后再执行 `git commit`；未经确认不要自行提交。
