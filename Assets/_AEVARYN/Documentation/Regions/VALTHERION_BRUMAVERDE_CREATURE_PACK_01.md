# Valtherion — Brumaverde Creature Pack 01

## Generated assets

Run **AEVARYN → Valtherion → Build Brumaverde Creature Pack** in the Unity Editor.

The builder creates three editable prefab foundations under
`Assets/_AEVARYN/Generated/Valtherion/Creatures`:

- `PF_MON_VAL_Wolf_01.prefab` — quadruped forest predator.
- `PF_MON_VAL_Slime_01.prefab` — gelatinous low-level creature with a visible core.
- `PF_MON_VAL_Treant_01.prefab` — corrupted bark guardian.

It also creates separate materials, Generic Animator Controllers, and five animation clips per creature:
Idle, Move, Attack, Hit, Death.

## Integration notes

- These are actual Unity-generated mesh-renderer prefabs assembled from primitive meshes, not final sculpted/retopologized character art.
- The rig is a transform hierarchy. It does not contain a humanoid Avatar, skin weights, blendshapes, or motion-captured animation.
- The prefabs include a root CapsuleCollider and the project's `AEVARYN.Combat.HealthComponent`.
- Add/configure the existing creature AI and spawn components in the scene/prefab workflow. Set NavMeshAgent dimensions to match each creature.
- Assign the resulting prefabs to Valtherion spawn tables only after a play-mode check of scale, ground contact, collider fit, animator transitions, and mobile performance.
- The generated controllers expose `MoveSpeed`, `Attack`, `Hit`, and `Death`. Gameplay code must drive these parameters; this builder does not silently modify existing AI scripts.

## Quality boundary

This pack moves the project beyond placeholder capsules by producing distinct, editable low-poly creature prefabs and animation clips. It is a functional visual foundation, not the final high-detail creature art promised for release. Final release assets still need sculpted silhouettes, UVs, authored textures, proper weighted rigs, polished animation, LODs, and in-device validation.
