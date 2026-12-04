# 实现原理

## 地图生成

`RoomGenerator.cs` 的核心流程：

1. 从 `generatorPoint` 开始，循环 `roomNumber` 次：
   - 实例化 `roomPrefab`；
   - 随机选一个方向（上/右/下/左）；
   - 按 `xOffset` / `yOffset` 移动 `generatorPoint`。
2. 给每个房间的四面墙按相邻关系开门（`SetupDoor`）。
3. 从起点做步数统计，找出最远的房间（`FindEndRoom`），标成终点颜色。
4. 把房间列表交给 `SmallMap` 画小地图。

## 房间

`Room.cs` 保存：

- 房间坐标；
- 四面的门/墙状态；
- 是否起点/终点；
- 房间类型（普通/终点）。

`WallType` 枚举描述墙的开口类型，生成时按相邻房间的位置决定。

## 战斗

| 脚本 | 作用 |
| --- | --- |
| `PlayerController.cs` | 移动、朝向、生命 |
| `Weapon_RayGun.cs` | 射线枪 |
| `WeaponAxe.cs` | 斧头（近战/投掷） |
| `HandKnife.cs` | 飞刀 |
| `GemBullet.cs` | 宝石子弹 |
| `Injured.cs` / `HealthBar.cs` | 受伤与血条 |
| `DamageNum.cs` | 伤害数字 |
| `Enemy_Pumpkin.cs` | 南瓜敌人 AI |
| `弹幕.cs` / `弹幕子弹.cs` | 敌人弹幕 |
| `CameraController.cs` | 相机跟随 |
| `SmallMap.cs` | 小地图 |
| `DragUIMap.cs` | 地图拖拽查看 |

## 场景

`SampleScene` 包含生成器、玩家、相机、UI 和小地图。

## 版本

`ProjectSettings/ProjectVersion.txt`：`2019.3.2f1`。