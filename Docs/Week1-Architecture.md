# BattleFramework-X 第 1 周架构说明

## 目标
- 在 `SampleScene` 交付可运行的竖切链路：
  - `Space`：释放 `BasicAttack`
  - `R`：重置战斗
- 保持逻辑解耦，便于面试讲解：
  - 技能负责流程编排，不做伤害计算
  - 伤害统一由 `CombatResolver` 处理
  - 运行时通信统一使用强类型 `struct` 事件

## 模块职责
- `BattleFramework.Core`
  - `EventBus`：类型安全的发布/订阅（`IGameEvent` + `struct`）
  - `FSM`：可复用的泛型状态机
  - `ObjectPool`：通用对象池
  - `ServiceLocator`：运行时服务注册与解析
  - `Logger`：按分类输出统一日志
- `BattleFramework.Data`
  - 读取 JSON `TextAsset`，解析 `skills_week1.json`
- `BattleFramework.Battle`
  - `UnitEntity` 纯 C# 领域实体
  - `SkillComponent` + `SkillExecutor` 技能执行流程
  - `TriggerSystem` 触发转发层
  - `EffectSystem` 生成 `DamageEffect`
  - `CombatResolver` 做最终伤害结算并发布伤害/血量/死亡事件
- `BattleFramework.UI`
  - `BattleDebugHud` 展示 HP、状态、冷却和最近事件
- `BattleFramework.Lua`
  - 第 1 周占位接口（`ILuaManager`、`ILuaSkillProxy`）
- `BattleFramework.App`
  - 场景启动装配、服务注入、输入处理、单位绑定

## 运行时主流程
1. `BattleBootstrapInstaller` 在 `SampleScene` 加载后自动创建 `BattleBootstrapMono`。
2. Bootstrap 向 `ServiceLocator` 注册 `IEventBus`、`ILogger`、`IConfigLoader`。
3. 从 `Assets/Configs/skills_week1.json` 加载技能配置。
4. 创建两个 `UnitEntity`：
   - 攻击者绑定场景对象（优先 `PlayerRoot` / 回退 `Unit`）
   - 防守者绑定场景对象（优先 `EnemyRoot` / 回退 `Defender`）
5. `Space` 触发施法：
   - `SkillComponent.TryCast`
   - `SkillExecutor` 发布施法请求事件
   - `TriggerSystem` -> `EffectSystem`
   - `CombatResolver` 结算并发布 `UnitDamaged`、`UnitHpChanged`、`UnitDied`
   - `SkillExecutor` 发布施法完成事件
6. `BattleDebugHud` 与日志系统订阅事件用于验收。

## 为什么伤害逻辑不放在技能里
- 技能只做编排，扩展新效果时更稳定。
- 伤害计算集中化后具备：
  - 公式一致性
  - 数值平衡更易维护
  - 回放/联机确定性更好
  - 可单独测试战斗数学逻辑

## 可扩展性说明
- 新增效果时优先扩展 `EffectSystem` 的输出和 `CombatResolver` 输入接口。
- 后续可替换 `ServiceLocator` 为 DI 容器，不影响 Battle 领域层。
- Lua 可在第 3 周通过 `ILuaSkillProxy` 接入。
- 网络同步可基于强类型事件和确定性输入扩展。

## 3D 表现升级说明
- 当前运行时已支持 3D 场景对象（`PlayerRoot`、`EnemyRoot`），并保留旧命名回退。
- 镜头和移动位于表现/控制层脚本，战斗领域类保持不变。
- 动画触发通过 `UnitAnimationBridgeMono` 订阅事件实现，继续保持逻辑与表现分离。
