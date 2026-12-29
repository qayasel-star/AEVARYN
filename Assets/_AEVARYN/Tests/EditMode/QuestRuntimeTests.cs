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
                new QuestObjectiveProgress { ObjectiveId="OBJ_KILL_001", TargetContentId="MON_VAL_001", Required=3 },
                new QuestObjectiveProgress { ObjectiveId="OBJ_TALK_001", TargetContentId="NPC_VAL_001", Required=1 }
            });

            Assert.IsTrue(quest.Activate());
            Assert.IsTrue(quest.AddProgressForTarget("MON_VAL_001", 3));
            Assert.AreEqual(QuestState.Active, quest.State);
            Assert.IsTrue(quest.AddProgressForTarget("NPC_VAL_001"));
            Assert.AreEqual(QuestState.Completed, quest.State);
            Assert.IsTrue(quest.ClaimReward());
            Assert.AreEqual(QuestState.RewardClaimed, quest.State);
        }

        [Test]
        public void QuestCannotProgressWhenInactive()
        {
            var quest = new QuestRuntime("Q_VAL_TEST", new[]
            {
                new QuestObjectiveProgress { ObjectiveId="OBJ_KILL_001", TargetContentId="MON_VAL_001", Required=1 }
            });
            Assert.IsFalse(quest.AddProgressForTarget("MON_VAL_001"));
        }
    }
}
