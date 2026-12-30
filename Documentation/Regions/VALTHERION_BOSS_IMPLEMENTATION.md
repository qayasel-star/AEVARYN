# AEVARYN — Valtherion boss implementation

## Shared runtime components
- BossPhaseController: advances through ordered health thresholds; phase definitions are configured per boss prefab.
- BossCombatController: schedules configurable circle or forward-cone attacks and emits telegraph/resolution events for warning graphics, particles, audio and animation.
- BossRewardOnDeath: grants XP once, publishes the boss content ID to quest progression and optionally spawns a configured reward pickup.
- HealthComponent: authoritative health and death signal.

## Prefab wiring
1. Add HealthComponent, BossPhaseController, BossCombatController and BossRewardOnDeath to the boss root.
2. Assign the player Transform to BossCombatController using SetTarget.
3. Configure phase thresholds in descending order (e.g. 0.70 then 0.35); add approved attack definitions and IDs.
4. Subscribe AttackTelegraphed to arena warning decals/VFX and AttackResolved to clear them.
5. Assign exact approved boss content ID, reward values, QuestProgressRelay and ExperienceRewardReceiver.
6. Assign a reward pickup prefab only after its item ID is approved.

## Valtherion identity mapping
- Malakar in the region and in the Catacombs is the same entity.
- Dragon of the Ruins, Queen of the Roots and Corrupted Treant are separate regional boss identities.
- This is shared infrastructure, not a replacement for approved boss visuals, bespoke moves, lore, animation assets or arenas.

## Limitations
Attack values are prototype parameters, not final balance. Circle/cone are initial attack shapes. Telegraph events need scene/prefab listeners to display warning graphics. No final 3D models, animations, VFX or arena scenes are created by these scripts. Unity compilation, prefab wiring, NavMesh, mobile performance and APK build remain to be validated in Unity.
