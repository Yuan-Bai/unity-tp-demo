# BattleFramework-X Agent Guide

## 🎯 Project Goal

This project is NOT a game.

This is a **high-quality combat framework SDK** designed to:

- Demonstrate senior-level Unity architecture
- Showcase scalable battle system design
- Support Lua hot-update
- Follow industry-level engineering practices
- Maximize interview competitiveness for AAA/mobile studios

---

## 🧠 Core Design Philosophy

1. Architecture First
2. Data-driven design
3. Event-driven communication
4. Composition over inheritance
5. Low GC allocation
6. Decoupled modules
7. Extensible systems

---

## 🏗 Core Architecture

### Modules

Core
- EventSystem
- FSM
- ObjectPool
- ServiceLocator
- Logger

Battle
- UnitEntity
- SkillSystem
- BuffSystem
- CombatResolver
- TriggerSystem
- EffectSystem

Data
- ConfigLoader
- JSON-driven configs

Lua
- LuaSkillProxy
- LuaManager

UI
- HUD only (minimal)

Network (optional)
- Sync prototype

---

## 🚨 Hard Rules

### ❌ NO string-based events
Use strongly typed struct events only.

### ❌ NO gameplay logic inside SkillBase
Skill controls flow only.
Effects handled by EffectSystem.

### ❌ NO direct damage calculation inside skills
Use CombatResolver.

### ❌ Avoid inheritance chains
Prefer component-based design.

---

## 📡 Event System Rules

- Events must implement `IGameEvent`
- Events must be `struct`
- No boxing allocations
- Type-safe Publish/Subscribe

---

## ⚔ Skill System Principles

Skill lifecycle:

Input
→ SkillComponent
→ SkillExecutor
→ TriggerSystem
→ EffectSystem
→ CombatResolver
→ EventBus

---

## 🔥 Lua Integration

- C# defines interface
- Lua implements behaviour
- Avoid high-frequency cross-language calls

---

## 🧩 Extensibility Goals

Framework must be extendable for:

- Frame sync networking
- AI behaviour trees
- Replay system
- Skill editor tools

---

## 🧪 Development Phases

Week 1:
- Core systems
- EventBus
- FSM
- UnitEntity skeleton
- Skill system base

Week 2:
- Effect system
- Buff system
- Data-driven skills

Week 3:
- Lua integration
- Performance optimization

Week 4:
- Replay system OR networking prototype

---

## 🎮 Visual Style

Minimalistic tech style.

Avoid heavy art dependency.

AI-generated icons allowed if copyright-safe.

---

## 🎯 Interview Objective

Be able to explain:

- Why damage logic is separated
- Event-driven architecture
- Low-GC design choices
- Lua integration strategy
- Scalability for large battle scenes

---

## Visual Asset Strategy (3D Update)

- Mixamo 3D Humanoid assets are allowed for presentation-layer development.
- Keep gameplay logic model-agnostic: business systems must not depend on specific meshes, rigs, or animation clips.
- Prefer animation/event bridge components in View layer; do not move combat logic into animation scripts.

---

## Camera Roadmap

Phase 1 (current target):
- Third-person smooth follow
- Mouse orbit (yaw/pitch clamp)
- Scroll zoom

Phase 2 (future):
- Camera collision/occlusion handling
- Lock-on targeting

---

## Training Collaboration Mode

- Default collaboration style: task cards + TODO scaffolding, not one-shot complete feature dumps.
- Each iteration should end with review checkpoints:
  - Runtime behavior works
  - Architecture boundaries are respected
  - Implementation choices are explainable in interview context

---

## Documentation Language Policy

- 项目文档默认使用中文（简体），包括但不限于 `Docs/*.md`、架构说明、任务记录、验收清单。
- 若因外部协作必须提供英文版本，需同时提供中文版本，或在同文档中附完整中文对照。
- Agent 在本项目中新增/更新文档时，默认产出中文内容；非文档代码标识符保持英文命名规范。
