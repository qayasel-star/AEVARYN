namespace AEVARYN.Core
{
    public readonly struct CharacterLevelChanged
    {
        public readonly int PreviousLevel;
        public readonly int CurrentLevel;
        public CharacterLevelChanged(int previousLevel, int currentLevel)
        {
            PreviousLevel = previousLevel;
            CurrentLevel = currentLevel;
        }
    }

    public readonly struct InventoryChanged
    {
        public readonly int SlotIndex;
        public InventoryChanged(int slotIndex) => SlotIndex = slotIndex;
    }

    public readonly struct CharacterDied { }
    public readonly struct CharacterRespawned { }
}
