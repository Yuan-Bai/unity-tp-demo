# 3D 实战训练实现说明

## 目标
- 将当前演示从 2.5D 占位表现升级为 3D 第三人称控制与镜头。
- 保持战斗核心架构不变（`Skill -> Trigger -> Effect -> CombatResolver -> EventBus`）。

## 已新增运行时组件
- `IPlayerInputReader`
- `LegacyInputFallbackReader`
- `InputSystemPlayerInputReader`（启用 `ENABLE_INPUT_SYSTEM` 时编译）
- `ThirdPersonCharacterMotorMono`
- `ThirdPersonCameraFollowMono`
- `UnitAnimationBridgeMono`

## 场景绑定优先级
1. `PlayerRoot`（回退：`Unit`）
2. `EnemyRoot`（回退：`Defender`）
3. `CameraRig`（缺失时自动创建）
4. `Main Camera`（自动挂到 `CameraRig` 下）

## 学员 TODO 清单
- [✔] 创建并配置 `Input Actions` 资产（New Input System），逐步替换直接按键轮询。
- [✔] 调整 `ThirdPersonCharacterMotorMono` 旋转阻尼，优化角色操控手感。
- [✔] 调整 `ThirdPersonCameraFollowMono` 灵敏度与平滑参数，找到你偏好的战斗镜头手感。
- [✔] 为 Mixamo 动作建立 Animator Controller（`Idle`、`Attack`、`Hit`、`Dead`）。
- [✔] 校验事件驱动动画映射：
  - `SkillCastResolvedEvent` -> `PlayAttack`
  - `UnitDamagedEvent` -> `PlayHit`
  - `UnitDiedEvent` -> `PlayDie`
- [ ] 下一轮加入相机避障（穿墙回拉/遮挡处理）。

## 验收检查
1. WASD 在 XZ 平面做相机朝向相关移动，方向正确。
2. 鼠标环绕与滚轮缩放正常，镜头不会翻转。
3. `Space` 施法仍会触发战斗事件链和 HUD 更新。
4. 现有核心测试无回退。
