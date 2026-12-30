# Valtherion — Character Asset Import Contract

This contract is the import target for the final approved character and creature designs. It deliberately does not create placeholder art or claim that a prefab is production-ready merely because a file exists.

## Required paths and stable IDs

- Creatures: `Assets/_AEVARYN/Art/Creatures/Valtherion/MON_VAL_001.prefab` through `MON_VAL_027.prefab`.
- NPC: `Assets/_AEVARYN/Art/NPC/Valtherion/NPC_VAL_001.prefab` through `NPC_VAL_020.prefab`.
- Preserve IDs exactly. Never derive identity from display names or rename an established ID.
- Keep source meshes/textures in an adjacent `Source` folder or the project's agreed art-source location; runtime prefabs remain in the paths above.

## Prefab hierarchy

Recommended root:
- Root GameObject named with the stable ID.
- Animator on the root or a documented rig root.
- Visual model beneath the root, with named mesh/skinned-mesh children.
- Gameplay collider(s) separated from decorative geometry.
- Optional hit-zone colliders on named child transforms.
- Optional LODGroup with authored LOD renderers.

## Import and runtime requirements

- Character forward axis must match Unity's +Z convention; feet rest on local Y=0.
- Root scale is positive and normalized consistently within the character category.
- Skinned meshes have a valid Avatar and root bone.
- Animator Controller is assigned before gameplay integration; clips use consistent naming and documented events.
- Every renderer material slot is populated. Use URP-compatible materials and shared material variants where practical.
- Colliders must match gameplay silhouette without enclosing excessive empty space.
- LODs must preserve silhouette and readable combat cues; do not reduce boss readability to meet budgets.
- Textures use platform-appropriate compression and sensible maximum dimensions. Avoid unique 4K maps on ordinary NPCs or common creatures.
- Avoid unnecessary bones, blendshapes, material slots, transparent surfaces and real-time lights.

## Minimum animation naming convention

Use a consistent controller vocabulary where applicable:
`Idle`, `Move`, `Run`, `Turn`, `Attack_01`, `Attack_02`, `Hit`, `Stagger`, `Death`, `Interact`.

Creature-specific locomotion and attack sets may extend this list. Bosses require separately authored phase transitions and telegraphs. NPCs require idle, locomotion and interaction coverage. Reusing a clip is acceptable only when the skeleton and motion are genuinely compatible.

## Validation

In Unity, run:
`AEVARYN → Validation → Validate Valtherion Character Assets`

The validator checks prefab presence, renderers, material slots, Animator/Avatar, colliders, mesh references, skinned-mesh root bones, root scale and LODGroup presence. Missing LOD is a warning; missing geometry, materials, Avatar or collider is an error.

A structural PASS does not certify visual fidelity, animation polish, rig deformation, mobile performance or compliance with the approved concept. Those require visual review and device profiling.

## Acceptance gate

A character is ready for region integration only after:
1. Its final model matches the approved design and has been visually reviewed.
2. Rig and deformation pass animation review.
3. Required locomotion, combat/interaction and death animations are present.
4. Materials render correctly in URP under Valtherion lighting.
5. Colliders and hit zones behave correctly in combat.
6. LODs and texture memory are profiled on target Android hardware.
7. The prefab passes the Unity validator with no errors.
