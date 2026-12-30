# Valtherion campaign wiring

- Add one QuestRuntimeBehaviour per authored quest and configure stable quest/objective/target IDs from the approved quest register.
- Add QuestCampaignDirector to the persistent region campaign object and place quest components in story order.
- Configure QuestProgressRelay with the quest components whose targets it should forward.
- Add NpcQuestOffer to the NPC that starts each quest; keep the approved NPC ID and quest assignment.
- Add QuestScenarioVisit trigger volumes for visit objectives; use scenario IDs from the regional manifest.
- Configure QuestRuntimeBehaviour rewardReceiver and XP reward for each quest.
- The campaign director advances only after the active quest reward is claimed. Connect the reward-claim UI/NPC interaction to ClaimActiveReward().
- Do not invent production quest IDs, narrative dialogue or item IDs; populate them from the approved quest/campaign content.
- Current runtime prototype does not yet serialize quest objective progress into the save file. Persistent quest saves remain a required integration task.
