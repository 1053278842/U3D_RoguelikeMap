# 整理记录

## 原始状态

`E:\!UnityItem\RoguelikeMap` 是 Unity 2019.3.2f1 工程，带 `Library` 缓存（150 MB），没有 README、文档和 Release。

## 这次做的

| 改动 | 说明 |
| --- | --- |
| 剔除缓存 | 只保留 `Assets`、`ProjectSettings`、`Packages`，仓库约 2 MB |
| `.gitignore` | 忽略 Unity 生成目录和构建产物 |
| `Assets/Editor/BuildRoguelike.cs` | 命令行构建入口 |
| `build.ps1` | 调 Unity batchmode 构建 |
| `Assets/Capture/CaptureDriver.cs`、`Assets/Editor/BuildCapture.cs` | 带 `-capture` 启动时逐帧截图，用于录 GIF |
| `README.md` | 落地页，含「开发时间与经验」 |
| `docs/` | 运行、原理、本记录 |

## 没有改的部分

- 场景、脚本、预制体、素材、数值全部保持原样。
- 没有升级 Unity 版本，`ProjectVersion.txt` 仍是 `2019.3.2f1`。

## 备注

- GIF 由 `BuildCapture` 构建的版本运行 `-capture` 参数生成（40 帧，1280×720）。
- Release 的 exe 用的是同一个构建，正常启动不会触发截图脚本。