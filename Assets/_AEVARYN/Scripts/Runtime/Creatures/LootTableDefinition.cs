using System;
using UnityEngine;

namespace AEVARYN.Creatures
{
    [Serializable]
    public sealed class LootEntry
    {
        public string ItemId;
        [Min(0f)] public float Weight = 1f;
        [Min(1)] public int MinimumAmount = 1;
        [Min(1)] public int MaximumAmount = 1;
    }

    [CreateAssetMenu(menuName = "AEVARYN/Loot/Loot Table", fileName = "Loot_")]
    public sealed class LootTableDefinition : ScriptableObject
    {
        [SerializeField] private LootEntry[] entries;
        [SerializeField, Min(0)] private int guaranteedRolls = 1;
        [SerializeField, Min(0)] private int bonusRolls;

        public LootEntry[] Entries => entries;
        public int GuaranteedRolls => Mathf.Max(0, guaranteedRolls);
        public int BonusRolls => Mathf.Max(0, bonusRolls);
    }
}
