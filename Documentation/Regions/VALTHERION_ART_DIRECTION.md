# Valtherion — visual production direction

## Core look
Stylized high-quality 3D epic fantasy. Slightly stylized proportions, strong readable silhouettes, rich authored materials and layered environmental storytelling. Not photorealistic, not anime, not childish, not generic low-poly.

## Regional palette
- Royal stone: warm pale limestone, varied by age and exposure.
- Royal blue: roof tiles, banners and selected architectural accents.
- Royal gold: trims, heraldry, ceremonial details and warm highlights.
- Forest green: layered foliage, moss and natural ground cover.
- Crystal blue: restrained magical accents, river glints and memory-related effects.

## Capital: Ciudad de Valtherion
A coherent modular kit of pale stone walls, blue/gold roof modules, buttresses, towers, arches, windows, balconies, gates, market stalls and castle pieces. The castle is the dominant skyline landmark. Required functional landmarks remain visually distinct: Castillo, Gran Mercado, Templo de Memoria, Academia de Combate, Posada León Dorado and Archivo de los Reyes.

## Environment quality
- Terrain transitions must blend naturally; avoid obvious tiled texture repetition.
- Trees need multiple silhouettes, trunk profiles, canopy forms and age variation.
- Rock formations and ruins use authored modular sets with controlled variation.
- Water should use a mobile-friendly shader with restrained reflections and clear shorelines.
- Fog is local and atmospheric; never obscure navigation, enemy telegraphs or quest targets.
- Lighting uses baked environment contribution plus limited dynamic lights for characters and combat.

## Character and creature presentation
Every approved NPC sheet determines face, hair, costume layers, materials, accessories, silhouette and signature pose. Creature sheets determine anatomy, scale, movement profile and attack language. Do not infer final appearance from a name alone. Keep approved individual designs as the source of truth.

## Android performance without visual identity loss
Use LOD groups, mesh compression, texture atlases where appropriate, ASTC/ETC2 platform variants, shared shader variants, GPU instancing for repeated foliage, baked lighting, occlusion culling and adaptive shadow distance. Preserve unique hero silhouettes, focal props, boss effects and architectural landmarks.
