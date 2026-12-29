using System;
using System.Collections.Generic;

namespace AEVARYN.Save
{
    [Serializable]
    public sealed class GameSaveData
    {
        public const int CurrentSchemaVersion = 1;
        public int SchemaVersion = CurrentSchemaVersion;
        public string SaveId;
        public long SavedAtUtcTicks;
        public CharacterSave Character = new CharacterSave();
        public List<InventorySaveSlot> Inventory = new List<InventorySaveSlot>();
        public List<EquipmentSaveSlot> Equipment = new List<EquipmentSaveSlot>();
        public List<string> CompletedQuestIds = new List<string>();
        public List<string> UnlockedRegionIds = new List<string>();
        public List<string> UnlockedPetIds = new List<string>();
        public List<string> UnlockedMountIds = new List<string>();
        public SettingsSave Settings = new SettingsSave();
    }

    [Serializable]
    public sealed class CharacterSave
    {
        public string CharacterName;
        public string ClassId;
        public string SpecializationId;
        public int Level = 1;
        public long Experience;
        public float Health;
        public float Energy;
        public float PositionX;
        public float PositionY;
        public float PositionZ;
        public string CurrentRegionId;
        public string CurrentScenarioId;
    }

    [Serializable]
    public sealed class InventorySaveSlot
    {
        public string ItemId;
        public int Amount;
        public bool Locked;
        public bool Favorite;
    }

    [Serializable]
    public sealed class EquipmentSaveSlot
    {
        public string ItemId;
        public int Slot;
    }

    [Serializable]
    public sealed class SettingsSave
    {
        public int GraphicsQuality = 1;
        public float MasterVolume = 1f;
        public bool ShowDamageNumbers = true;
    }
}
