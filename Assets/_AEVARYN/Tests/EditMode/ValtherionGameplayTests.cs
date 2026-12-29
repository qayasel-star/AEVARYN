using System;
using NUnit.Framework;
using AEVARYN.Character;
using AEVARYN.Combat;
using AEVARYN.Core;

namespace AEVARYN.Tests
{
    public sealed class ValtherionGameplayTests
    {
        [Test]
        public void ProgressionStopsAtLevelOneHundred()
        {
            var progression = new CharacterProgression(new GameEventBus());
            Assert.IsTrue(progression.AddExperience(long.MaxValue));
            Assert.AreEqual(CharacterProgression.MaxLevel, progression.Level);
            Assert.AreEqual(0, progression.ExperienceToNextLevel);
            Assert.IsFalse(progression.AddExperience(100));
        }

        [Test]
        public void DamageIsMitigatedAndCannotExceedRemainingHealth()
        {
            var random = new Random(12345);
            var result = CombatResolver.Resolve(100f, 0f, 100f, 0f, 2f, random);
            Assert.AreEqual(50f, result.Damage, 0.01f);
            Assert.IsFalse(result.Critical);

            var target = new CombatStats { MaxHealth=80f, CurrentHealth=30f };
            float applied = CombatResolver.ApplyDamage(ref target, 100f);
            Assert.AreEqual(30f, applied, 0.001f);
            Assert.AreEqual(0f, target.CurrentHealth, 0.001f);
        }
    }
}
