# Valtherion — Unity asset manifest

This manifest is the production target for authored Unity assets. It deliberately does not generate placeholder art and does not claim that concepts are completed 3D assets.

## Required scene assets
Create these exact scene files:
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_Capital.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_Brumaverde.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_Robledal.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_Eldoria.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_WhisperHills.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_CrystalRiver.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_AbandonedFortress.unity`
- `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_KingCatacombs.unity`

## Required authored prefabs
- NPC: `Assets/_AEVARYN/Art/NPC/Valtherion/NPC_VAL_001.prefab` through `NPC_VAL_020.prefab`.
- Creatures: `Assets/_AEVARYN/Art/Creatures/Valtherion/MON_VAL_001.prefab` through `MON_VAL_027.prefab`.
- Boss prefabs: unique identity assets for Malakar, Dragón de las Ruinas, Reina de las Raíces and Treant Corrompido. Malakar's regional and Catacombs appearance must share the same identity/model rig, with encounter-specific presentation data rather than a duplicate character.

## Visual quality acceptance
- Character silhouettes, anatomy, face, costume, materials and signature props match the approved character sheets.
- Creature families differ in silhouette and anatomy, not only palette.
- Capital buildings use a modular architectural kit while preserving the white-stone / blue-gold identity.
- Environment materials use region-specific authored palettes and controlled variation.
- Main characters and bosses receive authored rigs and animation sets; shared skeletons are permitted only where anatomy supports them.
- Boss attack indicators remain readable on mobile.
- Texture compression, mesh LOD, baked lighting, occlusion, overdraw and particle budgets are reviewed on target Android hardware.

## Validator
In Unity Editor use **AEVARYN → Validation → Validate Valtherion Production**. The tool reports missing scenes and prefab assets. A clean catalog check alone is not proof of visual completion.
