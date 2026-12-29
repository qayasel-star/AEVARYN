# Valtherion — regional implementation blueprint

## Approved identity
- Level range: 1–20.
- Initial NPCs: 20; reserve: NPC_VAL_021–030.
- Monster species: MON_VAL_001–027 (27 species).
- Regional bosses: Malakar, Dragón de las Ruinas, Reina de las Raíces, Treant Corrompido.
- Dungeon encounter: Catacumbas del Rey Sepultado / Malakar.
- Capital identity: pale stone, blue and gold roofs, castle, walls, market, memory temple, combat academy, Golden Lion inn and royal archive.

## Eight official scenarios
1. Ciudad de Valtherion
2. Brumaverde
3. Robledal Antiguo
4. Llanuras de Eldoria
5. Colinas de los Susurros
6. Río de Cristal
7. Fortaleza Abandonada
8. Catacumbas del Rey

## NPC launch identities
Aldric, Elowen, Garrick, Miriel, Capitán Edric, Seraphine, Thoren, Lysandra, Borin, Evelia, Maelor, Kaelen, Roswyn, Darius, Nessa, Ormund, Vaelis, Brynn, Isolde and Rowan.
Capitán Edric (NPC_VAL_005) is the same identity as dungeon boss Edric after corruption; do not create a duplicate person.

## Visual production rules
- Do not substitute generic humanoid or creature meshes as final art.
- Keep silhouettes, faces, costume materials, props, regional architecture and palette aligned with the approved character/environment briefs.
- Reuse modular architecture and optimized materials only when visual identity remains distinct.
- Use baked lighting, LODs, mobile-friendly shaders and controlled particle budgets.
- Keep boss telegraphs readable against foliage, water, stone and fog.
- All scene keys in the runtime catalog are logical keys. Actual Unity scenes must be created, assigned build settings and validated before the region is considered playable.

## Implementation status
Runtime catalog, NPC interaction contract, quest state runtime, creature state machine, boss phase controller and level-gated region gate have been added as code. This does not mean the region scenes, models, textures, animation clips, VFX, dialogue data or quest assets have been authored/imported yet.
