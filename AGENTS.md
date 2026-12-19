# Repository Guidelines

## Project Structure

用 Godot 4.8 .NET 版打开仓库中的 `明日黄花/project.godot`。以下路径均相对于 `明日黄花/`。

- `Scenes/Main.tscn` 是主场景（`project.godot` 用 `uid://b4617hiicsxqj` 引用）：地面 `StaticBody2D`（World 层，含 `PlatformSurface` 与 `CollisionShape2D`）、`Player`、`Enemy`、`Camera2D`。`Scenes/Player.tscn` 配置玩家状态机、玩家侧管理器与玩家词条；`Scenes/Enemy.tscn` 配置 `EnemyBase`、三个敌人管理器、受击盒与接触攻击盒。
- 输入动作在 `project.godot` 的 `[input]` 里：`RunLeft`(A) / `RunRight`(D) / `Jump`(Space) / `Attack`(鼠标左键)。`Player.MoveDirection` 读前两个，状态机读 `Jump` / `Attack`。
- 子弹有两个预制体，都挂 `Scripts/Player/Bullet/NormalBullet.cs`：`Scenes/NormalBullet.tscn`（基础弹，容器里只挂 `BulletSplitConfig`，默认分裂 3 发）与 `Scenes/SplitBullet.tscn`（分裂弹，容器为空）；命中派发、命中计数、穿透（`Player.tscn` 配 `pierceCount = 10`）、追踪、寿命与碰撞销毁等词条由 `Player.tscn` 的 `modsConfig` 提供，玩家发射的子弹（包括分裂弹）经继承容器集共享这些词条。直接实例化子弹不会自动拥有玩家侧词条。
- `Scripts/Player/` 放玩家本体（`Player.cs`、`Facings.cs`）、状态机（`StateMachine/`、`StateMachine/States/`）、子弹（`Bullet/`）与玩家侧管理器（`Managers/`）。
- `Scripts/Enemies/EnemyBase.cs` 是敌人基类（`[GlobalClass]`，`[Export] modsConfig`，`_Ready` 里自动加入 `Enemies` 组并向 `EnemyRegistry` 注册，`_ExitTree` 注销）；`Scripts/Enemies/EnemyRegistry.cs` 是静态敌人注册表；`Scripts/Enemy/Managers/` 是敌人侧管理器实现。注意目录名：`Enemies` 放敌人基类与注册表，`Enemy` 放具体管理器，不要混用。
- `Scripts/Managers/` 是三个管理器的抽象基类：`HealthManager`（受伤收口 + 血量）、`TakeDamageManager`（伤害 → 受伤模板方法）、`KnockbackManager`（击退请求 → `KnockbackUpdate` 逐帧词条）；具体实现按阵营放在 `Scripts/Player/Managers/` 与 `Scripts/Enemy/Managers/`。
- `Scripts/Core/` 放与玩法无关的设施：`Modifier/`（词条基类、容器、容器集、规则、比较器、序列号、配置基类）、`AttributeSet/`（`AttributeSet`、`AttributeInfo<T>`、`ModifierCalculate<T>`）、`ComponentModel/`（`ComponentContainer`）、`StateMachine/`（包装 `Stateless` 的状态机）、`ExtensionCanceledException/`（`StateFireCanceledException`）。
- `Scripts/Interface/` 放跨模块接口（子弹、战斗单位、命中收发、伤害 / 受伤 / 击退、属性宿主）；`Scripts/Bases/Modifiers/` 放词条钩子的抽象基类（`BulletInit` / `BulletUpdate` / `BulletCollisionResponse` / `BulletHit` / `BulletDespawn` / `BulletEmitInfo` / `Emit` / `CombatInit` / `CombatUpdate` / `CombatDeath` / `DamageCalculate` / `BeforeHurt` / `HurtCalculate` / `AfterHurt`）。
- `Scripts/Modifiers/` 放具体词条与其 `*Config`；`Scripts/Record/` 放载荷与结果（`DamageInfo*`、`HurtInfo*`、`KnockbackInfo*`、`DamageResult` / `HurtResult` / `KnockbackResult`、`DespawnReason`）、属性维度与黑板值槽（`Damage`、`Knockback`、`BulletSpeed`、`BulletElapsedTime`、`BulletHitCount`、`BulletHomingState`、`Invincibility`、`KnockbackVelocity`）以及 `HP` 资源。
- `Scripts/Boxes/` 放命中盒与受击盒：`Hitbox` / `Hurtbox` 是抽象基类（分别持有 `IHitSender` / `IHitReceiver`），具体节点为 `BulletHitbox`、`EnemyHitbox`、`PlayerHurtbox`、`EnemyHurtbox`。
- `Assets/Player/Movement/` 放玩家移动动画资源（`Animations/`、`Frames/{Idle,Run,Jump,Fall}/`）。
- `tests/` 放 gdUnit4 的 C# 测试：`[TestSuite]` 类 + `[TestCase]` 方法，会被编译进游戏程序集（只用于测试，不参与玩法）；运行方式见下。
- `addons/godot_ai/`（MCP / AI 编辑器插件，`project.godot` 另注册了运行期 autoload `_mcp_game_helper`）与 `addons/gdUnit4/`（测试框架）都是启用状态；`reports/` 是 gdUnit4 输出目录，已忽略。

## Build, Run, and Test

从仓库根目录进入项目目录，再按需执行命令。

```powershell
Set-Location .\明日黄花
dotnet build .\明日黄花.csproj  # Compile the Godot C# project
dotnet test .\明日黄花.csproj --settings .\.runsettings  # Run gdUnit4 tests via VSTest
godot --path .                  # Open/run the project in Godot
godot --headless --path . --editor --quit  # Import/check project in headless editor mode
```

项目用 `Godot.NET.Sdk/4.8.0` + `net11.0`；`Stateless` 5.21.0 驱动玩家状态机；`gdUnit4.api` / `gdUnit4.test.adapter` / `gdUnit4.analyzers` + `Microsoft.NET.Test.Sdk` 提供 C# 测试支持。`godot` 不一定在 PATH 里：必须用 4.8 .NET 版（本机 Godot 目录下还有 4.4 / 4.5.1 / 4.6.1 / 4.7.2 等旧版，不要混用），`.runsettings`（本地文件、被忽略）里 `GODOT_BIN` 记录了具体路径。

测试用例在 `tests/` 下：`[TestSuite]` 类 + `[TestCase]` 方法（`using GdUnit4; using static GdUnit4.Assertions;`），会被编进游戏程序集，所以改完先 `dotnet build`。两个入口等价：

```powershell
# 方式一：VSTest 适配器（IDE 同款；结果在 TestResults/）
dotnet test .\明日黄花.csproj --settings .\.runsettings

# 方式二：Godot 内置运行器（不经过 testhost；报告在 reports/report_N/）
godot --headless --path . -s res://addons/gdUnit4/bin/GdUnitCmdTool.gd -a res://tests --ignoreHeadlessMode
```

`TestResults/` 与 `reports/` 都是生成物。纯逻辑用例可直接 headless；用到节点 / 场景的用例加 `[RequireGodotRuntime]`。内置运行器退出码 `0` 通过、`100` 用例失败。

外部 `dotnet build` 会重写 `.godot/mono/temp/bin`。如果 Godot 编辑器正开着，它可能无法卸载旧程序集，控制台会出现 `NET: Failed to unload assemblies` 或 `Giving up on assembly reloading`；此时 C# 脚本和全局类可能停留在旧版本。保存场景后**完全关闭并重新打开编辑器**，不要只使用 Reload Project。Godot 侧对应问题见 [issue #78513](https://github.com/godotengine/godot/issues/78513)。

## Coding Style and Naming

Follow the existing C# style: braces on their own lines, `PascalCase` for types and public members, `camelCase` for locals and private fields. 缩进跟随文件现有风格（多数文件是 4 个空格，子弹侧若干新文件是 Tab），不要整文件重排缩进。Keep related player states in `Scripts/Player/StateMachine/States/`; put engine-independent reusable behavior under the matching `Scripts/Core/` area. Use descriptive file names matching their main type. Preserve Godot `.uid` sidecar files when moving or renaming scripts, and update scene references when changing node or resource paths. Match the surrounding language in comments; existing comments include Chinese.

### Godot C# 脚本类

- `[GlobalClass]` 的 C# 类名必须与文件名**完全一致（含大小写）**。例如文件名是 `Hitbox.cs`，类名就必须是 `class Hitbox`；`Hitbox.cs` 里写 `class HitBox`（或反过来）会让 Godot 的 `ScriptManagerBridge` 注册同一个类型两次，报 `An item with the same key has already been added. Key: Hitbox`，并导致全局类缺失、创建节点列表搜不到。
- 抽象类不会出现在"创建 Node"列表里，这是正常的。需要可实例化的命中盒时使用具体子类 `BulletHitbox` 或 `EnemyHitbox`，或新增一个非抽象、带 `[GlobalClass]` 的子类。
- 修改 `[GlobalClass]` 类名或增删此类脚本后，除了 `dotnet build`，还要重启编辑器让全局类缓存重新生成；只刷新文件系统不够。
- 不要提交 `.godot/`、`.mono/`、`reports/`、`*.DotSettings.user`、`TestResults` 等生成物。

## Modifiers (词条)

词条实现应尽量与宿主解耦，尽可能在不同地方都能运行：例如同一套词条逻辑既能挂在 `Player` 上，也能挂在 `NormalBullet` 上。不要在词条内部假定宿主的具体类型或节点结构，优先通过 `Modifier` 基类、`IModifierContainerNode`、`ICombatant`、`IBullet` 等通用抽象获取所需信息，把宿主专属的行为留给宿主自己实现。

### 容器与属性（硬约束）

- **词条是类，不是接口**：所有钩子（`BulletHit`、`HurtCalculate` 等）都是继承 `Modifier` 的抽象类；C# 单继承决定了一个词条只能继承一个钩子基类，需要多种行为时拆成多个词条。
- **精确类型分桶**：`ModifierContainer` 用 `Dictionary<Type, object>` 按 `typeof(T)` 分桶，`GetComponents<T>()` 不做子类型匹配。`ModifierConfig<T>` 的 `T` 决定词条进哪个桶；宿主用 `GetModifiers<BulletHit>()` 查，就必须以 `BulletHit` 为 `T` 注册。
- **一个词条实例只进一个桶**：`AddModifier<T>` 先往全局 `SortedSet<Modifier>` 里加，加不进就返回；同一个实例只在 config 的 `T` 桶里被查到。
- **`Sequence` 非零且唯一**：由 `Modifier` 构造函数自动分配（内部调用 `ModifierSequenceManager.GetSequence()`），配置里不要再手工传；`ModifierComparer` 先比 `Priority`（小者先）、再比 `Sequence`，`Sequence == 0` 会在加入 / 比较时抛 `ArgumentOutOfRangeException`。
- **跨钩子顺序不可调**：同一钩子内靠 `Priority` 定序，不同钩子之间的先后就是宿主的派发顺序（见下面的战斗管线）。
- **遍历与修改**：`GetComponents<T>()` 返回内部集合视图；`GetModifiers<T>()` 无论有没有 `ModifierRule<T>` 都只返回惰性序列（规则也是惰性串联），不会自动 `ToArray()`。遍历中可能增删同桶词条时由调用方先 `ToArray()` 快照（`EnemyBase` / `Player` 的 `CombatUpdate` 遍历、`Die`、`OnHitSend` 的 `BulletHit` 遍历与 `ModifierContainer.ClearModifiers()` 都如此）；不要反向修改返回集合。
- **容器集**：`ModifierContainerSet` 把多个容器合成一个视图并按 `Sequence` 去重；`IModifierContainerNode.AddChild(other)` 让宿主看见别的容器——子弹靠它继承玩家容器，`AttributeSet` 靠它看见宿主的词条。`ModifierRule<T>` 能在 `GetModifiers<T>` 时过滤 / 重排结果。
- **规则查询上下文**：`GetModifiers<T>()` 等价于 `GetModifiers<T>(null)`；带 `context` 的重载会原样传给 `ModifierRule<T>.GetRelatedModifiers(modifiers, container, context)`，不传时走两参数重载。核心不解释 `context` 的类型；`BulletCollisionContext` 目前由 `BulletHitbox` 的受击盒碰撞查询传入。规则必须挂在 `ModifierRule<T>` 桶（配置类型为 `ModifierConfig<ModifierRule<T>>`）。
- **击退叠加取最高规则**：`KnockbackUpdate.EnterContainer` 在同一容器自动加入 `KnockbackAddHighestOnlyRule`（`ModifierRule<ModifierCalculate<KnockbackVelocity>>` 桶）；`KnockbackAdd` 同时存在多个时，`KnockbackVelocity.CurrentValue` 的计算只让 `AddSpeed` 模长最大的一份生效，其余 `KnockbackAdd` 仍正常衰减并在到期时自摘除。所有 `KnockbackUpdate` 与 `KnockbackAdd` 都离开容器后自动规则也会一并移除。
- **属性黑板**：`AttributeSet` 是按类型索引的 `Dictionary<Type, object>`，每个维度一个 `AttributeInfo<T>`；`AddValue<T>` 同类型只能调一次，可能缺失时用 `GetOrAddValue<T>(value)` / `SetValue<T>(value)`。修饰词条继承 `ModifierCalculate<T>`，用 `AttributeInfo<T>.AddModifierCalculate` 挂载，`CurrentValue` 才带修饰；计数 / 进度这类只读值读 `BaseValue`。
- 属性链是级联的：`AttributeInfo<T>` → `AttributeSet` → 宿主（`Player` / `EnemyBase` / `NormalBullet` 都在构造函数里 `((IModifierContainerNode)Attributes).AddChild(this)`），所以挂在宿主容器上的 `ModifierCalculate<T>` 也会作用于全部属性。

### 配置与注册

在编辑器里配置词条用 `[GlobalClass]` 的 `ModifierConfig<T> : ModifierConfigBase`：参数放 `[Export]`，在 `CreateModifier()` 里直接 new 出词条即可（`Sequence` 由基类构造函数分配）。`CreateModifier()` 是 public，组合配置（如 `BulletSplitConfig` 的 `emit` / `bulletEmitInfo`）可直接调用子配置的 `CreateModifier()` 组装词条。可参考 `BulletElapsedTimeTimerConfig.cs` / `BulletLifetimeCompareConfig.cs`、`NormalEmitConfig.cs`、`HurtFlashConfig.cs`。

`ModifierContainerConfig` 是 `[GlobalClass]` 的 `Resource`，`configs` 是 `ModifierConfigBase[]`；宿主导出它（玩家叫 `modsConfig`，子弹叫 `modConfigs`），`_Ready` 里 `AddRangeTo(ModifierContainer)`。场景仍以内联 `SubResource` 为主；可复用词条包放在 `Assets/Modifiers/`（当前有 `Gale.tres` 疾风弹、`Heavy.tres` 重弹、`Pierce.tres` 穿透、`Knockback.tres` 击退、`Homing.tres` 追踪），它们不会自动装备，通过 `AddRangeTo` 注入宿主容器。

词条的 `DisplayName` / `Description` 要显式覆盖，默认会显示类名 / 空串。

### 子弹侧钩子

| 接口 | 派发时机 | 用途 |
| --- | --- | --- |
| `BulletInit.OnInit` | `NormalBullet._Ready` 末尾（场景词条注入之后） | 出生时的一次性配置 |
| `BulletUpdate.OnUpdate` | `NormalBullet._PhysicsProcess`（`IsDespawning` 早退之后） | 每物理帧；`BulletElapsedTimeTimer`（`Priority = -1`，累加 `BulletElapsedTime`）先于 `BulletLifetimeCompare`（默认 `Priority`，到点 `Despawn(Lifetime)`）；`BulletHoming` 周期索敌并限速转向 |
| `BulletCollisionResponse` | 子弹 `BodyEntered` / `BodyExited` + `BulletHitbox` 的 `BodyEntered` / `AreaEntered`（退出走对应的 `*Exited`）；`_PhysicsProcess` 里对 `GetCollidingBodies()` 派发 `OnCollisionUpdate` | 管"弹体怎么动"：`BulletHitResponse` 派发命中，`BulletSplit` 分裂，`BulletDespawnOnCollision` 撞墙消失（受击盒命中且穿透可用时可被兼容规则过滤） |
| `BulletHit.OnHit` | `NormalBullet.OnHitSend` 在伤害落地前按 `Priority → Sequence` 快照后遍历（不短路）；宿主不按目标去重 | 管"打成什么结果"：用 `ref DamageInfo` 改写伤害；需要弹体消失时自己调 `IBullet.Despawn` |
| `BulletDespawn.OnDespawn` | `IBullet.Despawn(reason)` 里、`QueueFree` 前 | 超时 / 命中 / 主动销毁都会走到；`reason` 区分 `Lifetime` / `Hit` / `OutOfScreen` / `Manual` |
| `BulletEmitInfo` + `EmitInfo` + `Emit` | 发射时（见下） | `BulletEmitInfo` 给预制体与弹种弹速倍率 `SpeedScale`；`EmitInfo` 提供位置、速度向量（方向 × 速率）、待继承容器与 `BulletCount`；`Emit` 决定形状并负责实例化与摆放 |

`NormalBullet._Ready` 不再自补 `BulletHitResponse`；命中派发由 `Player.tscn` 的 `BulletHitResponseConfig` 提供，子弹经继承容器看到它。`BulletHitResponse.Priority` 在代码里写死为 -100，保证先结算伤害再分裂 / 销毁，**不要在场景里配 `priority`**（`BulletHitResponseConfig` 没有这个导出字段，改了不生效）。`OnHitSend` 不维护已命中目标集合，每次调用都按一次新的命中结算并推进穿透计数；同一目标若被重复报告命中会再次扣血、击退并消耗穿透次数，因此不要在子弹与玩家容器同时挂多个命中派发词条。`BulletHit` 桶为空时命中默认不穿透（`OnHitSend` 末尾 `Despawn(Hit)`）。穿透采用与寿命相同的「计数 / 比较分离」：`BulletHitCounter`（`Priority = -1`）先把本次命中写入每颗子弹自己的 `BulletHitCount`，`BulletPierce`（默认 `Priority`）再读该计数与 `pierceCount` 比较、按 `(1 - damageDecayPerHit)^(count - 1)` 衰减伤害，`count >= pierceCount` 时在本次命中交付后 `Despawn(Hit)`。两者必须成对挂载（预设 `Assets/Modifiers/Pierce.tres` 同时包含两份配置）。

`BulletSplit` 不再自己实例化预制体，也不计算扇形方向：同一枚子弹只分裂一次（首次碰撞回调时把原子弹的位置、速度向量、外部容器与数量快照下来，延迟到帧末发射）；它不判断子弹是否仍在飞行，也不负责销毁原子弹。分裂时以 `BulletSplitEmitInfo(..., bulletCount)` 调用一次所持 `Emit.OnEmit`；`count`、`Emit` 与 `BulletEmitInfo` 由 `BulletSplitConfig` 的 `count`、`emit`、`bulletEmitInfo` 字段组合注入，形状由 `Emit` 决定。

`BulletDespawnOnCollisionConfig.AddTo` 除添加 `BulletDespawnOnCollision` 外，还会在同一容器自动加入 `BulletPierceDespawnOnCollisionRule`（`ModifierRule<BulletCollisionResponse>` 桶）。`BulletHitbox` 的碰撞响应查询通过 `GetModifiers<BulletCollisionResponse>(new BulletCollisionContext(Bullet, this, node))` 传入上下文；规则只有在本次为受击盒命中且容器集里同时存在 `BulletPierce` 与 `BulletHitCounter` 时过滤 `BulletDespawnOnCollision`，由穿透在次数用尽时 `Despawn(Hit)`；`NormalBullet` 的墙体 `BodyEntered` 查询不带上下文，仍由 `BulletDespawnOnCollision` 销毁。无可用穿透时规则不改变原行为；直接 `AddModifier<BulletCollisionResponse>(new BulletDespawnOnCollision())` 不会自动加规则。

### 发射链（`Emit`）

`Attack.Enter` 取出玩家的 `Emit` 与 `BulletEmitInfo`，对每个组合调用 `OnEmit(bulletEmitInfo, emitInfo)`；`emitInfo` 是 `PlayerEmitInfo`（`Position = Player.GlobalPosition`、`Speed = BulletSpeed.CurrentValue * (int)Facing * Vector2.Right`（方向 × 速率的 `Vector2`）、`InheritedContainers = [Player.ModifierContainerSet]`，`BulletCount` 默认 1）。`NormalEmit` 只依赖 `EmitInfo` 抽象：按 `BulletCount` 生成对称扇形（构造参数 `spreadAngleDegrees`，默认 60°；`NormalEmitConfig.spreadAngleDegrees` 可配；1 发时不旋转），每发用 `emitInfo.Speed.Rotated(angle) * bulletEmitInfo.SpeedScale` 设 `IBullet.Velocity`，在入树前把 `InheritedContainers` 逐个挂到子弹（跳过已有容器），`Parent.AddChild` 后设 `GlobalPosition = Position`，最后挂到 `EmitInfo.Parent`（当前是 `GetTree().CurrentScene`）。玩家的 `BulletSpeed` 基础值由 `baseBulletSpeed = 500` 在 `_Ready` 注册，词条通过该属性修改弹速；`SpeedScale` 只表示弹种基准倍率（默认 1）。

`BulletSplit` 使用同一入口：首次命中后延迟到帧末，构造 `BulletSplitEmitInfo(parent, 命中位置, 原子弹速度向量, inheritedContainers, count)` 并调用 `Emit.OnEmit`；`BulletSplit` 不持有扇形角度，也不逐发循环，形状完全由传入的 `Emit` 决定。`BulletSplitConfig` 通过 `emit`（`ModifierConfig<Emit>`，当前场景用 `NormalEmitConfig`）与 `bulletEmitInfo`（`ModifierConfig<BulletEmitInfo>`，当前场景用 `NormalBulletEmitInfoConfig`，指向 `SplitBullet.tscn`）两个子配置组装词条。分裂弹的速度向量为 `emitInfo.Speed.Rotated(angle) * SpeedScale`，其中 `SpeedScale` 来自 `bulletEmitInfo` 子配置，基准向量来自原子弹当前 `Velocity`；`InheritedContainers` 是原子弹外部容器（排除原子弹自身 `ModifierContainer`），因此分裂弹继承玩家容器但不继承原子弹自己的命中词条。

当前默认装配：发射侧配置（预制体、速度、存续时间计时 / 寿命比较、追踪）和命中侧配置（命中派发、命中计数、穿透、碰撞销毁）都挂在 **玩家** 的 `modsConfig`，玩家发射的子弹及分裂弹通过容器集继承并共享这些词条；`NormalBullet.tscn` 自身只保留 `BulletSplitConfig`（默认 `count = 3`），`SplitBullet.tscn` 不再挂词条。每颗子弹的命中计数与追踪状态存在自己的 `Attributes` 黑板中，因此共享词条实例不会串状态。命中派发词条不要在玩家容器与子弹自身容器各挂一份，否则同一次碰撞会被派发两次。

### 追踪与敌人注册表

- `EnemyRegistry`（`Scripts/Enemies/EnemyRegistry.cs`）是静态注册表，不依赖 autoload：`EnemyBase._Ready` 调 `Register(this)`，`_ExitTree` 调 `Unregister(this)`；提供 `All`、`TryGetNearest(position, maxDistance, out enemy)`、`TryGetNearestPosition(...)` 与 `CollectInRadius(...)`。查询跳过失效、已入队销毁和 `IsDead` 的敌人，不做 LINQ / 集合分配；词条里不要用 `GetNodesInGroup` 索敌。
- `BulletHoming` / `BulletHomingConfig`（`Scripts/Modifiers/`）：`turnRate` 为最大转向速度（度/秒，默认 `240`），`lockRadius` 为索敌半径（默认 `320`）；目标每 `0.2s` 用 `EnemyRegistry.TryGetNearest` 刷新一次，目标死亡或被释放或飞出半径时立即放弃并保持直线直到下次刷新。每帧只把当前速度方向朝目标旋转，单帧转角夹到 `turnRate * delta`，再用原速度大小重建速度向量，不改变速度大小；速度为零时不旋转。`Player.tscn` 的 `modsConfig` 默认挂载该配置并由发射出的子弹继承，`Assets/Modifiers/Homing.tres` 是可复用的同配置预设。
- 追踪的锁定目标与刷新倒计时存在每颗子弹自己的黑板 `BulletHomingState(Node2D? Target, double RefreshRemainingSeconds)` 中，不放进词条实例字段；因此即使把同一份 `BulletHomingConfig` 放进玩家容器被多发子弹共享，也各自独立锁定目标。

### 战斗单位钩子

`ICombatant`（`Speed` / `IsDead`，不暴露节点本身）是 `EnemyBase` / `Player` 的宿主抽象，同时继承 `IHitReceiver`、`IModifierContainerNode`、`IAttributeHolder`。

| 钩子 | 派发点 | 说明 |
| --- | --- | --- |
| `CombatInit` | `EnemyBase._Ready` / `Player._Ready` 末尾 | 场景词条注入之后 |
| `CombatUpdate` | `EnemyBase._PhysicsProcess`（重力之后）/ `Player._PhysicsProcess`（状态机之后） | 最终移动之前，可改 `Speed`；`Velocity` 由宿主用 `Speed + 击退` 重算 |
| `DamageCalculate` | `TakeDamageManager.TakeDamage`，类型翻译之前 | 管道：返回新 `IDamage`，`null` 取消 |
| `BeforeHurt` | `HealthManager.Hurt`，结算之前 | 只通知，不能改载荷、不能取消 |
| `HurtCalculate` | `HealthManager.Hurt`，通知之后 | 管道：返回新 `IHurt`，`null` 取消 |
| `CombatDeath` | `EnemyBase.Die` / `Player.Die`，`QueueFree` 前 | 快照后派发 |
| `AfterHurt` | `TakeDamageManager.TakeDamage`，`HealthManager.Hurt` 之后 | 读 `HurtResult`；受伤被取消时不派发 |

伤害 / 受伤链上的钩子只依赖 `HealthManager`（用 `HealthOwner` 拿宿主节点），不要求宿主实现 `ICombatant`；需要视觉 / 位置就自己把 `HealthOwner` 转成 `CanvasItem` / `Node2D`（`HurtFlash` 是范例）。无敌由 `Invincible`（`HurtCalculate`，读 `Attributes` 的 `Invincibility`）+ `InvincibleOnHurt`（`AfterHurt`，用 `Task` 定时挂 / 摘恒真的 `InvincibleBuff`）实现，`PlayerHealthManager` 不持有计时器。

## 玩家状态机（`Stateless`）

- `PlayerStateMachine : StateMachine<PlayerState, PlayerTrigger>` 在 `Player._Ready` 里 `Setup`：默认状态 `Idle`，递归把 `StateMachine` 下的状态节点收进 `Factory`，按场景嵌套 `SetSubstateOf`，再由 `SetPermits` 配置初始转移与转移表。层级为 `Normal → Ground → Idle/Run`、`Normal → Airborne → Fall/Jump`，`Attack` 与 `Normal` 平级。
- 状态类实现 `IState<PlayerState, PlayerTrigger>`（基类 `PlayerStateBase`），用 C# 继承复用逻辑（`Run : Ground : Normal`、`Jump / Fall : Airborne : Normal`），`base.Update(delta)` 先跑父状态；不需要逻辑的叶子可以直接用 `PlayerEmptyState`（编辑器里选 `state`）。
- `UpdateMode` 默认 `Manual`，由 `Player._PhysicsProcess` 调 `StateMachine.Update`；若改成 `Idle` / `Physics`，必须停掉手动调用，否则每帧更新两次。
- 触发转移用 `TryFire(trigger)`；本帧不想继续跑旧状态逻辑时用 `TryFireAndThrowIfCanFire`，它抛 `StateFireCanceledException`，由 `StateMachine.Update` 捕获。
- 新增状态：在 `States/` 加 `[GlobalClass]` 类 → 在 `PlayerState` / `PlayerTrigger` 加枚举值 → 在 `Player.tscn` 的 `StateMachine` 下挂节点（嵌套关系即 superstate）→ 在 `PlayerStateMachine.SetPermits` 补转移。

## 战斗管线

命中到受伤的固定顺序（改这里必须同步 `策划案/词条设计.md`）：

1. 碰撞入口：`BulletHitbox`（`Area2D`，mask 指向 `EnemyHurt`）收到 `AreaEntered` 后遍历 `BulletCollisionResponse`；`BulletHitResponse` 找到对端 `Hurtbox` 并调 `hitbox.HitSender.OnHitSend(hurtbox.HitReceiver)`。`NormalBullet` 自身的 `BodyEntered` / `BodyExited` 也派发同一批响应（墙体方向），两条路径共用一套词条。
2. 发送：`NormalBullet.OnHitSend` 不按目标去重，每次命中报告都进入结算；先用 `AttributeInfo<Damage>` 构造 `DamageInfo`（位置取 `GetHitReceiverInfo()` 里的 `PositionInfo`，方向取 `Velocity`，速度为 0 时退化为指向目标），快照 `BulletHit` 后逐个 `OnHit` 改写伤害；再组装 `ComponentContainer<IHitInfo>`：`DamageInfoForEnemy(amount)` + `KnockbackInfoForEnemy(damage.Direction * Knockback)`，交给 `receiver.OnHitReceive`。当前实现**丢弃返回值**（`OnHitResolved` 仍是计划项）。穿透由 `BulletHitCounter`（`Priority = -1`）把命中数写入 `BulletHitCount`，`BulletPierce`（默认 `Priority`）读计数比较上限并衰减伤害，达到 `pierceCount` 时先交付最后一次命中再 `Despawn(Hit)`，后续碰撞报告在入口被 `IsDespawning` 拦截。
3. 接受：`EnemyBase.OnHitReceive` / `Player.OnHitReceive` 只认成对类型，先逐个 `ITakeDamage.TakeDamage` 收集 `DamageResult`；只要有一次 `IsDamageApplied == false`（类型不匹配或被计算管道取消）就整体返回，本次击退一并跳过；否则再收集 `KnockbackInfo*` → `KnockbackManager.ApplyKnockback(ref ...)` → `KnockbackResult`。返回值是 `ComponentContainer<IHitResult>`，发送方目前不用，但词条可以依赖它被正确填充。
4. 伤害 → 受伤：`TakeDamageManager.TakeDamage` 是模板方法：`DamageCalculate` 管道（`null` 取消）→ `TryGetHurtAmount` 做类型翻译（不成对返回 false）→ `CreateHurt(amount)` 构造 `HurtInfoFor*` → `HealthManager.Hurt`（内部先 `BeforeHurt` 通知、再 `HurtCalculate` 管道、最后 `ApplyHurt` 校验类型 + 扣血 + 致命时 `Die`，返回 `HurtResult`）→ `AfterHurt`。最终返回 `DamageResult(IsDamageApplied, DamageInfo, HurtResult)`。
5. 销毁：子弹统一走 `IBullet.Despawn(DespawnReason)`：先置 `IBullet.IsDespawning`，再派发 `BulletDespawn`，最后 `QueueFree`；重复调用被忽略。`BulletLifetimeCompare`（`Lifetime`）、`BulletDespawnOnCollision`（`Manual`，受击盒命中且穿透可用时被规则过滤，见上）以及没有命中词条时的默认命中都会调它；`BulletSplit` 不负责销毁原子弹。不要在词条里直接 `QueueFree`；子弹与 `BulletHitbox` 的提前返回也读 `IsDespawning`，不要用 `IsQueuedForDeletion()`。
6. 击退与运动分离：击退速度存黑板 `KnockbackVelocity`（BaseValue 0）。`KnockbackManager` 把一次击退包成 `KnockbackUpdate`（`CombatUpdate` 词条，持有 `getSpeed` / `isActive` 委托）并挂进宿主的 `CombatUpdate` 桶；它的 `EnterContainer` 再往同一容器挂一个 `KnockbackAdd`（`ModifierCalculate<KnockbackVelocity>`），`OnUpdate` 每帧把采样到的击退速度写进 `AddSpeed`。窗口到期时 `OnUpdate` 调用 `RemoveModifier<CombatUpdate>(this)` 自摘除，`ExitContainer` 用原容器移除自己挂的 `KnockbackAdd`。宿主遍历 `CombatUpdate` 必须 `.ToArray()` 快照（自摘除会改动 `SortedSet`）；宿主在移动前把 `Speed + knockback` 写进 `Velocity`，移动后再减回。
7. HP 与无敌：`HealthManager._Ready` 里 `Duplicate()` 复制 `HP` 资源，避免同场景多实例共用；无敌窗口由 `Invincibility` 属性 + `Invincible` / `InvincibleOnHurt` 维护。
8. `EnemyHitbox` 目前只发送 `DamageInfoForPlayer`（`CreateKnockbackInfo` 尚未接入），接触攻击的击退还没生效；要接线时按 `KnockbackInfoForPlayer` 的曲线委托补。

层号（`project.godot` 已命名，位值为 `2^(n-1)`）：4 World(8) / 6 Player(32) / 7 Enemy(64) / 8 PlayerHurt(128) / 9 EnemyHurt(256) / 10 PlayerHit(512) / 11 EnemyHit(1024) / 12 PlayerProjectile(2048) / 13 EnemyProjectile(4096) / 14 Hazard(8192) / 15 Pickup(16384) / 16 Interactable(32768) / 17 Trigger(65536) / 18 Destructible(131072)。现状：玩家本体 6 + mask World，敌人本体 7 + mask World，`PlayerHurtbox` = 8，`EnemyHurtbox` = 9，`BulletHitbox` = 10 且 mask 9，`EnemyHitbox` = 11 且 mask 8，子弹刚体 = 12 + mask World；13–18 已命名但暂未使用。

## 文档同步

`策划案/词条设计.md` 是词条系统的设计文档，含大量"待落地"计划（§2.2.3 的 `OnHitResolved`、`IEmitPlan` / `EmitPlan`、`IStatusReceiver`、`IHealth` 等），不要把计划当现状：当前行为以代码与本文件为准。文档里也残留着与代码不一致的历史描述（例如旧 `BulletHitConfig.priority` 可配），发现时以代码为准并顺手修正。改战斗管线或发射链时，同步更新对应小节（伤害管线 §2.5、战斗单位钩子 §2.2.2、发射侧 §3.2）。

## Communication

使用中文回复。

## Tests and Review

There is no repository-defined formatting command; the gdUnit4 suite above (`dotnet test` or the Godot runner) is the only automated test entry. At minimum, `dotnet build` and run the suite after C# changes, and launch the relevant scene in Godot to check runtime behavior. For pull requests, describe the behavior changed, list validation performed, link related issues when applicable, and include screenshots or a short recording for visible scene/UI changes.

改动发射 / 子弹词条后，在 `Main.tscn` 里用玩家（左键）发射：确认朝当前朝向出弹、命中 `Enemy` 会扣血、朝空旷处按 `BulletLifetimeCompareConfig.lifetimeSeconds`（当前 `Player.tscn` 使用默认值 5 秒）消失；改分裂时确认命中后按 `BulletSplitConfig.count`（默认 3，当前 `NormalBullet.tscn` 未覆盖即为 3）生成扇形分裂弹，且分裂弹也按寿命消失。

改动战斗管线后，除 `dotnet build` 外至少验证三点：子弹命中 `Enemy` 会扣血、闪红、被击退并在约 10 发后死亡；`Enemy` 接触玩家会扣血并进入 1 秒无敌；朝空处射击时子弹仍按寿命消失。

改动战斗单位钩子后，额外确认 `Enemy.tscn` 的 `modsConfig` 能挂载词条、受击闪红只在实际掉血时触发，并检查敌人死亡 / 释放时控制台无词条生命周期报错。

### 词条落坑清单

- 手工把 `Sequence` 置 0（正常构造不会）→ `AddModifier` 抛 `ArgumentOutOfRangeException`。
- 遍历中增删同桶词条 → `InvalidOperationException`（`Collection was modified...`）；`GetModifiers<T>()` 不会自动快照，先 `ToArray()`（`Die`、`OnHitSend` 的命中遍历、`EnemyBase` / `Player` 的 `CombatUpdate` 遍历、`ModifierContainer.ClearModifiers()` 都这么写）。`Despawn` 派发 `BulletDespawn` 时没有快照，销毁词条里不要再增删同桶词条。
- `AddValue<T>` 同类型调两次 → 抛异常；值槽用 `GetOrAddValue<T>(value)`，只读值读 `BaseValue`。
- 物理回调里 `AddChild` / 改 `Shape` → 先 `Callable.From(...).CallDeferred()`（`BulletSplit` 的写法）。
- 命中回调里 `QueueFree` 后继续访问节点 → 入口先 `IsDespawning` / `IsInstanceValid` 早退。
- `AfterHurt` 不查 `IsHurtApplied` / `AppliedHurt > 0` → 0 伤害或被无敌拒绝时也会闪红、回血。
- 在 `HurtCalculate` / `DamageCalculate` 里改载荷类型 → 敌人 / 玩家的 `HurtInfo*`、`DamageInfo*` 不能互换；用 `HurtAmount` / `Amount` 读值，改值就按原类型重建。
- 绕过 `ITakeDamage.TakeDamage` 直连 `HealthManager.Hurt` → 会跳过 `AfterHurt` 与宿主的击退结算。
- 把 `ICombatant` 当节点用 → 接口不暴露节点；需要位置 / 视觉时转 `HealthManager.HealthOwner`。
- 临时击退 / 无敌词条不摘除 → 属性链上残留 calculate 槽位；`KnockbackUpdate.ExitContainer` 必须用原容器移除自己挂的 `KnockbackAdd`（`OnUpdate` 到期自摘除时会触发它）；`InvincibleOnHurt` 仍是 `Task.Delay` + `RemoveModifierCalculate` 的范例。
- 带 `Tween` 的词条不在 `ExitContainer` 里清理 → 移除后仍改宿主颜色（`HurtFlash` 已实现）。
- `BulletLifetimeCompare` 单独挂载 → 没有 `BulletElapsedTimeTimer` 写时间，子弹永不超时；两者必须同容器或经容器集继承。
- `BulletPierce` 单独挂载 → 没有 `BulletHitCounter` 写 `BulletHitCount`，穿透词条不会衰减也不会销毁；两者必须成对挂载。只挂 `BulletHitCounter` 也会被宿主视为存在命中词条而不走默认命中销毁，因此不能把计数词条当作无副作用的常驻词条单独加入。同容器内重复挂多份 `BulletHitCounter` 会在每次命中重复累加计数（与重复挂 `BulletElapsedTimeTimer` 叠加时间同理），每个子弹共享视图只应保留一份。
- 绕过 `BulletDespawnOnCollisionConfig.AddTo`、直接 `AddModifier<BulletCollisionResponse>(new BulletDespawnOnCollision())` → 不会自动获得 `BulletPierceDespawnOnCollisionRule`，同容器有穿透时仍会在受击盒命中时被碰撞销毁抢先结束；通过配置（或场景内联的同名 Config）挂载才会自动带上规则。
- `Hitbox.Container` 只有 `BulletHitbox` 有值（`NormalBullet` 的 `Setup` 传了容器）；`EnemyHitbox` 走自己重写的 `OnCollisionEntered`，不要读 `Container`。

## Commits

提交信息使用中文、保持简短，并沿用 Conventional Commit 风格前缀，例如 `feat: 新增子弹限时词条`、`fix: ...`、`refactor: ...`。每个提交保持单一目的。

提交前必须交由人工审核：先说明改动内容并给出拟用的提交信息，确认后再执行 `git commit`；未经确认不要自行提交。
