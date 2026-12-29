using UnityEngine;

namespace AEVARYN.Data
{
    public enum CharacterClassId { Knight, Mage, Assassin, Hunter }
    public enum SpecializationId
    {
        Defender, Paladin, Destroyer,
        Pyromancer, Cryomancer, Arcanist,
        Shadows, Poison, Duelist,
        Sniper, Trapper, BeastTamer
    }

    [CreateAssetMenu(menuName = "AEVARYN/Character/Class Definition", fileName = "Class_")]
    public sealed class CharacterClassDefinition : ScriptableObject
    {
        [SerializeField] private CharacterClassId classId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string visualIdentity;
        [SerializeField] private SpecializationDefinition[] specializations;

        public CharacterClassId ClassId => classId;
        public string DisplayName => displayName;
        public string VisualIdentity => visualIdentity;
        public SpecializationDefinition[] Specializations => specializations;
    }

    [CreateAssetMenu(menuName = "AEVARYN/Character/Specialization", fileName = "Spec_")]
    public sealed class SpecializationDefinition : ScriptableObject
    {
        [SerializeField] private SpecializationId specializationId;
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string combatRole;
        [SerializeField, TextArea] private string visualIdentity;

        public SpecializationId Id => specializationId;
        public string ContentId => contentId;
        public string DisplayName => displayName;
        public string CombatRole => combatRole;
        public string VisualIdentity => visualIdentity;
    }
}
