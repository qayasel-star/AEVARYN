# Valtherion — quickest playable test

This creates a temporary greybox scene to validate the player loop before final authored assets are imported.

## Requirements
- Unity 6.7 LTS installed.
- Project opened with the packages required by the project.
- The repository's Assets folder imported without compiler errors.

## Generate scene
1. Open the Unity project.
2. Wait for script compilation to finish.
3. Select **AEVARYN → Valtherion → Create Playable Brumaverde Prototype**.
4. Open `Assets/_AEVARYN/Scenes/Regions/Valtherion/VAL_Brumaverde_Prototype.unity`.
5. Press Play.

## Controls
- PC: WASD / arrow keys to move; right mouse button + mouse to rotate camera; click ATACAR.
- Android touch: drag on the left side to move; drag on the right side to rotate camera; tap ATACAR.
- The wolf capsule is a temporary enemy to validate health, pursuit and damage.

## Scope
The scene tests a minimum loop: player movement, third-person camera, health, enemy detection/chase/attack and melee damage. All primitive objects are temporary greybox placeholders. They do not replace the approved NPC/monster/architecture designs or their final 3D assets.

## Android test
After the project compiles and the scene works in Editor:
- Add the generated scene to Build Profiles / Scenes in Build.
- Switch platform to Android, ARM64, IL2CPP.
- Build a development APK and test on the target phone.
- Record installed size, frame rate, RAM, heat, battery and crashes.
Do not treat this test scene as the finished Valtherion region or as proof of the under-1-GB target.
