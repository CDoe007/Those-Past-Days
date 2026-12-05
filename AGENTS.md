# Repository Guidelines

## Project Structure

用 Godot 4.7.2 .NET 版打开仓库中的 `明日黄花/project.godot`。以下路径均相对于 `明日黄花/`。

- `Scenes/Main.tscn` 是主场景。`Scenes/Player.tscn` 配置玩家状态和发射词条，并引用普通子弹场景 `Scenes/NormalBullet.tscn`。
- `Scripts/Player/` 包含玩家行为和状态机，普通子弹的宿主脚本位于 `Scripts/Player/Bullet/NormalBullet.cs`。
- `Scripts/Core/` 存放可复用的状态机、词条容器、属性和组件抽象。`Scripts/Interface/` 定义子弹及其词条的行为接口，`Scripts/Modifiers/` 存放具体词条与配置，`Scripts/Record/` 存放发射数据类型。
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

## Coding Style and Naming

Follow the existing C# style: four-space indentation, braces on their own lines, `PascalCase` for types and public members, and `camelCase` for locals and private fields. Keep related player states in `Scripts/Player/StateMachine/States/`; put engine-independent reusable behavior under the matching `Scripts/Core/` area. Use descriptive file names matching their main type. Preserve Godot `.uid` sidecar files when moving or renaming scripts, and update scene references when changing node or resource paths. Match the surrounding language in comments; existing comments include Chinese.

## Modifiers (词条)

词条实现应尽量与宿主解耦，尽可能在不同地方都能运行：例如同一套词条逻辑既能挂在 `Player` 上，也能挂在 `NormalBullet` 上。不要在词条内部假定宿主的具体类型或节点结构，优先通过 `IModifier`、`IModifierContainerNode` 等通用接口获取所需信息，把宿主专属的行为留给宿主自己实现。

需要在编辑器中配置词条时，可参考 `BulletLifetime.cs` 和 `BulletLifetimeConfig.cs`。前者通过 `IBulletInit` 实现子弹初始化行为，后者通过 `[Export]` 暴露寿命参数，并在 `ModifierInit()` 中创建词条实例。

## Communication

使用中文回复。

## Tests and Review

There are no repository-defined test or formatting commands. At minimum, build after C# changes and launch the relevant scene in Godot to check runtime behavior. For pull requests, describe the behavior changed, list validation performed, link related issues when applicable, and include screenshots or a short recording for visible scene/UI changes.

改动发射或子弹词条后，在 `Main.tscn` 中用玩家发射子弹，按改动范围检查发射方向、碰撞响应或超时消失。验证寿命时，朝空旷处发射，避免子弹提前碰撞。

## Commits

提交信息使用中文、保持简短，并沿用 Conventional Commit 风格前缀，例如 `feat: 新增子弹限时词条`、`fix: ...`、`refactor: ...`。每个提交保持单一目的。

提交前必须交由人工审核：先说明改动内容并给出拟用的提交信息，确认后再执行 `git commit`；未经确认不要自行提交。
