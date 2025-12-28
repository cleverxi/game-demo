# game-demo（Unity）— Chrono Time Debt 最小可玩 Demo

大三在读，用 Unity 做了一个“借时间→触发追债→自动倒放回安全位置”的小型可玩原型。项目里没有导入任何模型/贴图，场景和角色（卡通小猫 / 小狗）都是运行时用基础几何体拼出来的，开箱即跑。

## 我做了什么

- **核心机制：时间债（Time Debt）**
  - Shift 超速、Space 冲刺、被敌人打到都会“借时间”累积时间债
  - 时间债达到阈值后会进入“追债”，角色会自动倒放一小段时间（回到更安全的位置）
- **基础对战**
  - 鼠标左键近战攻击（扇形范围），敌人会追击并在近距离造成伤害
- **HUD**
  - 左上角显示生命、时间债、当前状态与操作提示

## 运行环境

- Unity Editor：**2022.3.62f3c1**（见 [ProjectVersion.txt](file:///d:/game-demo/ProjectSettings/ProjectVersion.txt)）
- 包依赖：见 [manifest.json](file:///d:/game-demo/Packages/manifest.json)

## 0基础快速开始（Editor 里跑起来）

1. 用 Unity Hub 安装 **Unity 2022.3.62f3c1**  
2. Unity Hub → `Add`/`Open` 项目 → 选择本仓库根目录（能看到 `Assets/`、`Packages/`、`ProjectSettings/` 的那个文件夹）  
3. 打开后直接点 `Play` 就能看到场景自动生成并开始运行（不依赖任何场景文件）

## 操作说明

- **WASD**：移动  
- **Shift（按住）**：超速（持续借时间）  
- **Space**：冲刺（一次性借时间）  
- **鼠标左键**：攻击  

小技巧：想快速看到“追债倒放”，就多用 Shift/Space 把时间债借到阈值。

## 代码结构（我把东西都塞进一个脚本里了）

代码基本都在一个文件里：  
- [SimpleBootstrap.cs](file:///d:/game-demo/Assets/Scripts/SimpleBootstrap.cs)

里面包含：
- `SimpleBootstrap`：运行时创建灯光、相机、地面、围栏、花草树云、猫/狗角色，并把逻辑组件挂上去  
- `ChronoPlayerController`：玩家移动/冲刺/攻击 + 触发追债时的倒放处理  
- `ChronoTimeDebt`：时间债累积、阈值触发追债、清空债务  
- `ChronoRewindRecorder`：记录位置/朝向快照，用于倒放  
- `CollectorChaserAI`：敌人追击与近距离攻击（命中会给玩家加时间债）  
- `ChronoHud` / `SimpleCameraRig`：HUD 与跟随相机

## 苏州科技大学 区块链2312季熙隆

