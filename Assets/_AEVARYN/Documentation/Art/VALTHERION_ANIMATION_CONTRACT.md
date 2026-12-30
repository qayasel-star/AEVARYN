# Valtherion animation import contract

## Player Animator parameters
Float: MoveSpeed
Bool: Grounded
Triggers: Attack, Dodge, Death

## Creature Animator parameters
Float: MoveSpeed
Triggers: Attack, Hit, Death
Bool: Dead

## Required player clips
Idle, Walk, Run, Start, Stop, TurnInPlace, BasicAttack, SkillCast, Dodge, HitReact, Death, Interact, Gather, Mount, Dismount.

## Required creature clips
Idle, Move, Attack, HitReact, Death; add Fly, Swim, Burrow or Climb only for species whose anatomy requires them.

## Boss requirements
Malakar: Idle, locomotion, each telegraphed attack, impact recovery, phase transition, stagger, death. Keep attack anticipation readable and avoid VFX obscuring floor danger zones.

## Technical rules
- Use one consistent humanoid avatar for humanoid characters where feasible.
- Creature rigs are family-specific; do not force incompatible anatomy into humanoid rigs.
- Root motion is disabled by default for gameplay locomotion; enable only for authored attacks that explicitly require it.
- Use animation events only for cosmetic/audio timing; authoritative damage windows remain in combat scripts.
- Provide mobile compression settings and test memory/CPU cost on target Android hardware.
- Drivers currently expose parameters and triggers only. Final animation clips and Animator Controllers must be authored/imported and assigned in prefabs.
