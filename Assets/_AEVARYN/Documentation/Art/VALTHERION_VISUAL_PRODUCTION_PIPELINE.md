# AEVARYN — Valtherion final visual production pipeline

## Approved visual target
Stylized high-end 3D fantasy, readable silhouettes, expressive material response, rich but controlled color, handcrafted architectural rhythm. No anime, toy-like proportions, photorealistic grit or generic recolors.

## Environment reference
Brumaverde direction: damp green meadow, ancient broad-canopy oaks, mossy pale limestone ruins, winding stone path, blue-clear river and waterfall, distant mountain skyline, low morning mist and warm volumetric sunlight. The approved generated concept image is a visual target only; it is not a Unity scene or a 3D asset.

## Asset production order
1. Hero character: neutral base body, class silhouette, modular armor sockets, weapon sockets, humanoid rig.
2. Valtherion NPC: 20 unique identities; reuse base rigs and modular clothing only where silhouette and identity remain distinct.
3. Creatures: 27 approved species; prioritize Brumaverde encounter creatures, then region-wide roster.
4. Malakar: unique boss silhouette, armor/stone anatomy, readable attack tells, phase variants and defeat state.
5. Environment: terrain, oak variants, limestone ruins, path modules, river/waterfall, foliage, capital modular kit, fortress and catacombs.
6. Animation: locomotion, idle, turn, attack, hit, dodge, cast, death; boss-specific attacks and phase transitions.
7. VFX: fire, frost, arcane, healing, impact, boss telegraphs and environmental ambience.

## Unity import acceptance
- Models: FBX, correct scale (1 Unity unit = 1 m), applied transforms, clean pivots, named material slots, collider proxy, LOD0/1/2, mobile polygon budget and documented texture sets.
- Characters: humanoid rig where applicable, consistent avatar mapping, modular attachment sockets, root-motion policy documented per clip.
- Animation: clips named consistently, no unintended root drift, loop flags set intentionally, transitions tested at 30 FPS.
- Materials: URP-compatible, texture atlases where practical, ASTC mobile texture variants, no unnecessary shader variants.
- VFX: short overdraw-conscious bursts, bounded particle counts, pooled where repeatedly spawned, telegraphs visible against all Valtherion ground materials.
- Every asset must have an owner ID and source file; no placeholder primitives may pass final art review.

## Current repository state
- Existing environment kit and seven scenario scenes are explicitly greybox.
- The VFX generator creates reusable first-pass particle prefabs, not final hand-authored effects.
- Animation drivers bind Animator parameters but do not contain animation clips.
- Final production models, rigged clips, sculpted environments, texture sets and final VFX textures are not yet present in the repository.
