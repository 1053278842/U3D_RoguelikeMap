# 怎么运行

## 环境

| 项目 | 要求 |
| --- | --- |
| 直接玩 | Windows 10 / 11，64 位 |
| 打开工程 | Unity 2019.3.2f1（2020.3 可用） |
| 构建 | Unity 编辑器 + Windows Build Support |

## 直接玩

从 [Release](https://github.com/1053278842/U3D_RoguelikeMap/releases) 下载 `RoguelikeMap-1.0.0.exe`，解压后运行 `RoguelikeMap.exe`。

## 用 Unity 打开

1. Unity Hub → `Add` → 选本仓库根目录
2. 打开 `Assets/Scenes/SampleScene.unity`
3. 点 `Play`

## 命令行构建

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe"
```

产物：`Build\RoguelikeMap.exe` + `RoguelikeMap_Data`。

## 目录

```
Assets/          工程资源（场景、脚本、预制体、素材）
ProjectSettings/ 工程设置
Packages/        包依赖
build.ps1        构建脚本
docs/            文档
```