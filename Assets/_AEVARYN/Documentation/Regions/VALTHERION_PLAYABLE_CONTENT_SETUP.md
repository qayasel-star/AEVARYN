# Valtherion — playable content setup

## Regional population
- Put RegionSpawnDirector in each active region scene.
- Configure approved creature prefabs, content IDs, level bands, alive caps, respawn delay and spawn anchors.
- Assign the player transform and current level using SetPlayer.
- Creature prefabs need HealthComponent and CreatureBrain; add CreatureLootOnDeath only when approved loot pickup prefabs exist.

## Dungeon encounter
- Add DungeonEncounterDirector to the dungeon controller object.
- Configure ordered waves, spawn prefabs, anchors, final boss prefab and player transform.
- Place trigger volumes at the entrance and configure gate colliders. Call Begin(playerTransform) from the entrance interaction.
- Boss prefabs need HealthComponent and BossCombatController; use BossRewardOnDeath for reward and quest progress.
- Configure the exit gate and completion event to unlock the return route / reward chest.

## Prototype caveats
- Wave definitions and loot tables are inspector data, not the approved complete content database.
- Add actual approved creature IDs, boss IDs and item IDs before production use.
- Test NavMesh, collider layers, trigger setup and spawn positions in Unity.
- No final meshes, animation clips, VFX, boss mechanics or dungeon environment art are created by these runtime scripts.
