# Repository Guidelines

## Project Structure

The Godot project is in `明日黄花/`. Open that directory (the one containing `project.godot`) in Godot 4.7.2 with .NET support. Gameplay and reusable C# code live under `Scripts/`: `Player/` contains player behavior and its state hierarchy; `Core/` contains state machine, modifier, attribute, and component abstractions; `Template/` is available for templates. Scenes are in `Scenes/` (`Main.tscn`, `Player.tscn`). The `addons/godot_ai/` directory is a Godot editor/runtime add-on. There is no separate test project or test directory currently.

## Build, Run, and Test

Run commands from the project directory:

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

## Communication

使用中文回复。

## Tests and Review

There are no repository-defined test or formatting commands. At minimum, build after C# changes and launch the relevant scene in Godot to check runtime behavior. For pull requests, describe the behavior changed, list validation performed, link related issues when applicable, and include screenshots or a short recording for visible scene/UI changes.

## Commits

提交信息使用中文、保持简短，并沿用 Conventional Commit 风格前缀，例如 `feat: 新增子弹限时词条`、`fix: ...`、`refactor: ...`。每个提交保持单一目的。

提交前必须交由人工审核：先说明改动内容并给出拟用的提交信息，确认后再执行 `git commit`；未经确认不要自行提交。
