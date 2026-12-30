# Valtherion — Gameplay and Animation Wiring

## New runtime components

- `World/RegionSpawnDirector`: creates configured creature populations, enforces level bands and alive caps, assigns the player as target, and respawns defeated creatures.
- `Creatures/CreatureAnimationDriver`: maps creature movement speed and CreatureBrain state changes to Animator parameters/triggers.
- `Player/PlayerAnimationDriver`: maps CharacterController speed and grounded state to the protagonist Animator.
- `Combat/PrototypePlayerAttack`: triggers the player's attack animation when an attack input is accepted.

## Animator parameter contract

Player and creature locomotion:
- Float `MoveSpeed`
- Bool `Grounded` (player controller)
- Trigger `Attack`
- Trigger `Dodge` (player controller)
- Trigger `Hit` (creature driver public method)
- Trigger `Death`
- Bool `Dead` (creature driver)

Parameter names can be changed in each component Inspector. Animator Controllers must contain matching parameters and transitions. The scripts do not create animation clips or controllers.

## Scene setup

1. Import the final approved character/creature models and configure their rigs and Animator Controllers.
2. Add `PlayerAnimationDriver` to the player root. Assign the Animator on the visual child.
3. Add `CreatureAnimationDriver` to each creature root. Assign its Animator and optional NavMeshAgent.
4. Create an empty scene object named `ValtherionSpawnDirector` and add `RegionSpawnDirector`.
5. Assign the player transform and configure one entry per species used in that scenario: stable content ID, approved prefab, level range, alive cap, respawn delay and authored spawn points.
6. Bake NavMesh for the walkable terrain and ensure creature agents are placed on the baked surface.
7. Test target acquisition, chase, attack, death, respawn and animation transitions in Play Mode.

## Current boundaries

This is runtime wiring, not finished animation production. Final clips, rigged models, Animator Controllers, attack timing, hit reactions, boss phase animation, root-motion decisions and mobile profiling remain asset/integration work. The spawn director only produces entries explicitly assigned in the Inspector; it does not fabricate the missing 27 species prefabs or approved spawn placements.
