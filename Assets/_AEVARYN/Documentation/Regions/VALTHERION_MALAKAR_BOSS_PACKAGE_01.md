# Malakar — Boss Package 01

## Unity generation

Run **AEVARYN → Valtherion → Build Malakar Boss Package**.

Creates:
- `Generated/Valtherion/Malakar/PF_BOSS_VAL_MALAKAR.prefab`
- Obsidian, ancient gold, bone, soul-fire and shroud materials.
- `AC_Malakar.controller` with phase and combat triggers.
- Health component configured to 1,800 prototype HP.
- Three phase definitions:
  - Sepulchral Awakening — 100% health, x1.0 damage.
  - Memory Shatter — 65% health, x1.25 damage.
  - King Beyond Death — 30% health, x1.6 damage.
- Three attack definitions:
  - Grave Cleave — forward cone, 4.5 range, 38 damage.
  - Soul Pulse — circle, 7 range, 28 damage.
  - King's Wrath — forward cone, 6 range, 52 damage.

## Scene hookup

1. Generate the prefab in Unity Editor.
2. Assign the player Transform through `BossCombatController.SetTarget` or an encounter trigger.
3. Place a floor NavMesh or boss arena collision below the prefab.
4. Add the prefab to the Catacombs boss encounter and configure its reward component separately.
5. Test telegraph visibility, attack range, phase transitions, collider size and defeat event in Play Mode.

## Quality boundary

This is an actual Unity prefab generator with editable boss hierarchy, materials, health, phase data and attacks. The visual body is assembled from primitive meshes and the Animator Controller contains trigger states but not authored animation clips. It is therefore a functional boss blockout, not the final sculpted Malakar model or final boss animation/VFX. Do not ship it as final art without replacing the primitive geometry and authoring the animation set.
