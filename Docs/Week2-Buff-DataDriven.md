# BattleFramework-X 第 2 周收尾说明（Buff + 数据驱动技能）

## 目标
- 补齐 `BuffSystem`，支持 `AttackUp` 与 `BurnDot`。
- 将技能效果扩展为 `effects[]`，并保持旧配置兼容。
- 在 `SampleScene` 运行时完成 `Space` 轮转施法演示：
  - `BasicAttack` -> `Rally` -> `Ignite` -> 循环。

## 核心改动
- 新增 Buff 领域类型：
  - `BuffId`
  - `BuffDefinition`
  - `BuffSystem`
- 新增技能效果类型：
  - `SkillEffectType`
  - `SkillEffectTarget`
  - `SkillEffectDefinition`
- `SkillDefinition` 新增 `Effects` 字段，保留 `BaseDamage` 兼容旧链路。
- `UnitEntity` 新增：
  - `AttackModifier`
  - `EffectiveAttack`
  - `SetAttackModifier(...)`
- `CombatResolver` 伤害公式改为使用 `EffectiveAttack`。
- `EffectSystem` 支持按顺序执行多效果：
  - `Damage` -> `CombatResolver`
  - `ApplyBuff` -> `BuffSystem`

## 数据驱动与兼容策略
- `SkillConfigEntry` 新增可选 `effects`。
- 新增配置模型：
  - `SkillEffectConfigEntry`
  - `BuffConfigEntry`
- 映射规则（`SkillDefinitionMapper`）：
  1. `effects` 为空：回退为旧 `baseDamage` 单一伤害效果。
  2. `effects` 存在：优先使用 `effects`。
  3. 非法 effect 条目仅告警并跳过，不中断整包加载。

## 运行时行为
- `BattleBootstrapMono` 在每帧调用：
  - `_buffSystem.Tick(_attacker, deltaTime)`
  - `_buffSystem.Tick(_defender, deltaTime)`
- Buff 重施规则：同类型不叠层，仅刷新持续时间并重置 Tick 计时。
- `R` 重置会清空双方 Buff 状态与攻击修正。

## 配置示例（当前 `skills_week1.json`）
- `BasicAttack`：目标伤害。
- `Rally`：给施法者施加 `AttackUp`（+8，5 秒）。
- `Ignite`：给目标施加 `BurnDot`（4 秒，每 1 秒触发周期伤害）。

## 验收清单
1. `Space` 每次按下按顺序轮转技能：`BasicAttack -> Rally -> Ignite`。
2. 施放 `Rally` 后，HUD 中 Attacker 的 `ATK +` 数值提升，5 秒后回落。
3. 施放 `Ignite` 后，Defender 按 1 秒间隔持续掉血，约 4 秒后停止。
4. `R` 重置后，双方 `AttackModifier` 清零，Dot 不再继续触发。
5. EditMode 测试新增项通过：
  - `BuffSystemTests`
  - `EffectSystemTests`
  - `SkillDefinitionMapperTests`
  - `SkillConfigLoaderTests`
  - `CombatResolverTests` 攻击修正用例
