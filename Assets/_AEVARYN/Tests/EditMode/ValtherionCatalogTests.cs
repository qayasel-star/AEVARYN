using NUnit.Framework;
using AEVARYN.World;

namespace AEVARYN.Tests
{
    public sealed class ValtherionCatalogTests
    {
        [Test]
        public void ApprovedContentCountsArePreserved()
        {
            Assert.AreEqual(8, ValtherionRegionCatalog.Scenarios.Length);
            Assert.AreEqual(20, ValtherionRegionCatalog.NpcIds.Length);
            Assert.AreEqual(27, ValtherionRegionCatalog.CreatureIds.Length);
            Assert.AreEqual(4, ValtherionRegionCatalog.RegionalBosses.Length);
            Assert.AreEqual(10, ValtherionRegionCatalog.ReservedNpcIds.Length);
        }

        [Test]
        public void ScenarioAndBossReferencesAreValid()
        {
            Assert.IsTrue(ValtherionRegionCatalog.Validate(out var error), error);
        }

        [Test]
        public void NpcEdricUsesApprovedIdentity()
        {
            Assert.AreEqual("NPC_VAL_005", ValtherionRegionCatalog.NpcIds[4]);
            Assert.AreEqual("Capitán Edric", ValtherionRegionCatalog.NpcNames[4]);
        }
    }
}
