# Valtherion VFX Visual Pack 01 — integración

El paquete externo `AEVARYN_Valtherion_VFX_VisualPack_01.zip` contiene 16 texturas RGBA individuales y un atlas 4×4.

## Instalación del paquete
Extraer `Textures/` dentro de:
`Assets/_AEVARYN/Art/VFX/Valtherion/Textures/`

No copiar la carpeta completa anidada: los PNG deben quedar directamente dentro de `Textures`.

## Generación de prefabs
En Unity ejecutar:
`AEVARYN > Valtherion > Build Texture-Based VFX Prefabs`

El editor crea un material de partículas y un prefab por textura en:
- `Assets/_AEVARYN/Art/VFX/Valtherion/Materials/`
- `Assets/_AEVARYN/Prefabs/VFX/Valtherion/`

## Catálogo incluido
Holy Rune Circle, Fire Explosion, Frost Crystal Burst, Arcane Purple Burst, Nature Bloom, Red Summoning Rune, Impact Sparks, Arcane Blue Projectile, Poison Cloud, Shadow Vortex, Divine Beam, Ice Spike Burst, Lava Eruption, Aether Shield, Teleport Smoke y Wind Slash.

## Estado real
Son texturas visuales generadas y prefabs procedurales de partículas preparados por código. No equivalen todavía a efectos finales animados diseñados a mano. El origen tenía un patrón de tablero integrado; se aplicó una máscara automática para suprimir el fondo neutro. Revisar halos y núcleos blancos en Unity antes de aprobarlos para distribución. No se ha ejecutado Unity en este entorno, por lo que la compilación y el render deben validarse en el proyecto.
