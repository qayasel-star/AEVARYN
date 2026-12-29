using NUnit.Framework;
using AEVARYN.Quests;

namespace AEVARYN.Tests
{
    public sealed class QuestRuntimeTests
    {
        [Test]
        public void QuestCompletesOnlyAfterAllObjectives()
        {
            var quest = new QuestRuntime("Q_VAL_TEST", new[]
            {
                new QuestObjectiveProgress { ObjectiveId="MON_VAL_001", Required=3 },
                new QuestObjectiveProgress { ObjectiveId="NPC_VAL_001", Required=1 }
            });

            Assert.IsTrue(quest.Activate());
            Assert.IsTrue(quest.AddProgress("MON_VAL_001", 3));
            Assert.AreEqual(QuestState.Active, quest.State);
            Assert.IsTrue(quest.AddProgress("NPC_VAL_001"));
            Assert.AreEqual(QuestState.Completed, quest.State);
            Assert.IsTrue(quest.ClaimReward());
            Assert.AreEqual(QuestState.RewardClaimed, quest.State);
        }

        [Test]
        public void QuestCannotProgressWhenInactive()
        {
            var quest = new QuestRuntime("Q_VAL_TEST", new[]
            {
                new QuestObjectiveProgress { ObjectiveId="MON_VAL_001", Required=1 }
            });
            Assert.IsFalse(quest.AddProgress("MON_VAL_001"));
        }
    }
}
