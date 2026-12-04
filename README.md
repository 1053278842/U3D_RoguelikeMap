# U3D_RoguelikeMap

**随机走出一张地牢地图，拿枪清怪：一个小型 Roguelike 射击原型。**

2023 年 6 月做的项目：用随机游走生成房间和走廊、自动开门、标记起点和最远房间，再配上玩家、敌人、武器和弹幕。地图生成是核心，战斗是附带的。

![游戏画面](docs/images/gameplay.gif)

## 开发时间与经验

| 项 | 内容 |
| --- | --- |
| 开发时间 | 2023 年 6 月 |
| 起点 | 想练程序化地图生成，顺便补一套战斗 |
| 技术栈 | Unity 2019.3.2f1、C#、TileMap/Sprite、2D 物理 |
| 规模 | 1 个场景、28 个脚本、约 2 MB 资源 |

**当时学到的东西**

- 随机游走生成房间：每次随机选方向、按偏移量铺下一个房间，重复 `roomNumber` 次；
- 房间之间的门：根据相邻房间的相对位置决定哪面墙开口；
- 用 BFS/步数找「最远房间」，作为终点并变色；
- 小地图：把房间列表按坐标画到 UI 上；
- 武器/弹幕：射线枪、斧头、飞刀、南瓜敌人的弹幕；
- 伤害数字、血条、相机跟随这些 UI/表现层细节。

**现在回看**

- 地图生成部分最完整，房间连通性和终点标记都跑通了；
- 战斗和武器是「能玩」的程度，没有做数值平衡；
- 这是四个 Unity 项目里代码量最大的一个（28 个脚本），从「照着教程做」过渡到了「自己拼系统」。

## 这是什么

一个俯视角 Roguelike 射击原型：

- 开局随机生成一张由房间组成的地图（起点、终点、死路都有）；
- 玩家在房间里移动、射击，敌人会追击和发射弹幕；
- 小地图显示已探索的房间；
- 清完敌人/到达终点即为目标（原型阶段）。

## 能干什么

- **看地图生成**：`RoomGenerator.cs` 随机游走 + 开门 + 找最远房间，改 `roomNumber` 就能改地图规模。
- **看小地图**：`SmallMap.cs` 把房间坐标画到 UI 上。
- **看武器系统**：射线枪、斧头、飞刀各有独立脚本，弹幕系统也在一起。
- **看敌人**：`Enemy_Pumpkin.cs`、`弹幕.cs`、`弹幕子弹.cs` 是一套完整的敌人+弹幕。
- **直接玩**：Release 里是免安装包。

## Quick Start

**直接玩**

1. 从 [Release](https://github.com/1053278842/U3D_RoguelikeMap/releases) 下载 `RoguelikeMap-1.0.0.exe`
2. 解压后运行 `RoguelikeMap.exe`

**用 Unity 打开**

1. 安装 Unity **2019.3.2f1**（2020.3 也能打开）
2. Unity Hub → Add → 选本仓库目录
3. 打开 `Assets/Scenes/SampleScene.unity`，点 Play

**命令行构建**

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe"
```

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| `WASD` | 移动 |
| 鼠标左键 | 射击 / 使用武器 |
| `Tab` / 小地图 | 查看已探索房间 |
| 走到房间边缘 | 进入相邻房间 |

- 地图每次进入都不同（随机种子）；
- 起点和终点房间有颜色区分；
- 敌人会追击并发射弹幕。

## 工程结构

```
Assets/
├── Scenes/SampleScene.unity
├── scripts/
│   ├── Scence/            # RoomGenerator、Room、小地图、相机
│   ├── Player/            # PlayerController、武器
│   ├── Enemy/             # 南瓜敌人、弹幕
│   └── UI/                # 血条、伤害数字
├── Prefabs/               # 房间、敌人、子弹、武器
├── Sprites/               # 像素素材
└── Animation/             # 角色/特效动画
```

## 怎么实现的

```mermaid
flowchart LR
    A["RoomGenerator<br/>随机游走 N 次"] --> B["Room<br/>房间 + 四面门"]
    B --> C["SetupDoor<br/>按相邻关系开门"]
    C --> D["FindEndRoom<br/>最远房间作终点"]
    D --> E["SmallMap<br/>小地图"]
    F["PlayerController"] --> G["武器/弹幕"]
    H["Enemy_Pumpkin"] --> I["弹幕发射"]
```

- 生成器从起点开始，每次随机选一个方向，按 `xOffset/yOffset` 铺下一个房间；
- 相邻房间根据相对方向互相开门；
- 用步数找离起点最远的房间作为终点并染色；
- 小地图把房间的世界坐标缩放到 UI 上绘制。

## 文档

- [怎么运行](docs/getting-started.md)：Unity 版本、打开、构建
- [实现原理](docs/architecture.md)：生成算法、房间、战斗
- [整理记录](docs/changes.md)：相对原工程的改动

## 说明

- 素材和教程参考来自公开的 Roguelike 教程，版权归原作者。
- 战斗数值没有做平衡，属于原型。
- 构建产物未签名，Windows 可能提示未知发布者。