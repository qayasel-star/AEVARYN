# Catacumbas del Rey Sepultado — Scene Blockout 01

## Generate
Run **AEVARYN → Valtherion → Build King Catacombs Scene** in Unity Editor.

Scene output:
`Assets/_AEVARYN/Generated/Valtherion/Catacombs/SCN_VAL_KingCatacombs_Blockout.unity`

## Included layout
- Entrance Hall.
- Hall of Memory.
- Sepulcher / Malakar arena.
- Two connecting corridors.
- Repeated modular stone pillars and capitals.
- Soul braziers with point lights.
- Seven sealed sarcophagi.
- Floor rune markers and royal dais.
- Entrance and sepulcher seal gate placeholders.
- Player entry and Malakar boss placement markers.

## Integration
Open the generated scene and add it to Build Settings only after reviewing it. Add the player's spawn/controller, encounter director, enemy waves, dungeon completion/exit logic and Malakar prefab in the Inspector. Gate objects currently provide visual doors and trigger colliders only; they are not yet wired to the dungeon state machine.

## Technical / art status
This is a Unity-generated modular greybox scene using primitive geometry and simple materials. It provides spatial layout, collision surfaces, lighting anchors and encounter staging. It is not final environment art: custom stone meshes, UVs, trim sheets, decals, authored textures, fog volumes, audio, polished lighting and mobile performance validation remain outstanding.
