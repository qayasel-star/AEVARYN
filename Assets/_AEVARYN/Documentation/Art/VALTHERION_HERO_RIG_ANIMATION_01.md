# Valtherion Hero Rig + Animation Set 01

Generator: `Assets/_AEVARYN/Editor/ValtherionHeroRigAndAnimationBuilder.cs`

Unity menu: **AEVARYN → Valtherion → Build Hero Rig And Animation Set**

Generates:
- A modular blue-and-gold armored hero prefab with a named transform skeleton.
- Separate editable material assets for armor, gold, cape, skin, and steel.
- Generic animation clips: Idle, Run, Attack, Dodge, Death.
- Animator Controller with MoveSpeed, Attack, and Dodge parameters, idle/run transitions, and attack/dodge triggers.
- Prefab controller binding.

## Integration
The generated prefab is saved under `Assets/_AEVARYN/Generated/Valtherion/Hero/`. The existing player controller and animation driver should be wired to the generated Animator parameters after importing the prefab.

## Production status
This is an actual generated Unity prefab hierarchy and editable animation curves, not a finished artist-authored character. The current body pieces use primitive-derived capsule meshes parented to articulated transforms; it is a rigged visual prototype. It is not a skinned production humanoid mesh, does not contain motion-captured animation, and has not been run or performance-tested in Unity/Android. Final character sculpt, UVs, textures, deformation weights, facial work, and animation polish remain necessary.
