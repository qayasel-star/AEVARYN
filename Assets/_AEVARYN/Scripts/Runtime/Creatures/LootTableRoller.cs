using System;
using System.Collections.Generic;

namespace AEVARYN.Creatures
{
    public static class LootTableRoller
    {
        public static List<(string itemId, int amount)> Roll(
            LootTableDefinition table, Random random)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            if (random == null) throw new ArgumentNullException(nameof(random));

            var drops = new List<(string itemId, int amount)>();
            var entries = table.Entries;
            if (entries == null || entries.Length == 0) return drops;

            int rolls = table.GuaranteedRolls + random.Next(table.BonusRolls + 1);
            for (int roll = 0; roll < rolls; roll++)
            {
                float totalWeight = 0f;
                foreach (var entry in entries)
                    if (entry != null && !string.IsNullOrWhiteSpace(entry.ItemId) && entry.Weight > 0f)
                        totalWeight += entry.Weight;
                if (totalWeight <= 0f) break;

                double pick = random.NextDouble() * totalWeight;
                LootEntry selected = null;
                foreach (var entry in entries)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.ItemId) || entry.Weight <= 0f) continue;
                    pick -= entry.Weight;
                    if (pick <= 0d) { selected = entry; break; }
                }
                if (selected == null) continue;

                int min = Math.Max(1, selected.MinimumAmount);
                int max = Math.Max(min, selected.MaximumAmount);
                drops.Add((selected.ItemId, random.Next(min, max + 1)));
            }
            return drops;
        }
    }
}
