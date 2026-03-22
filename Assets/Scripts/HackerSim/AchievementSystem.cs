using System.Collections.Generic;

namespace HackerSim
{
    public class AchievementSystem
    {
        private readonly HashSet<string> unlocked = new();

        public IReadOnlyCollection<string> Unlocked => unlocked;

        public void Evaluate(GameState s)
        {
            if (s.cheatsEnabled) return;

            UnlockOnCondition(s.targetsHacked >= 1, "First Breach");
            UnlockOnCondition(s.targetsHacked >= 5, "Pattern Intruder");
            UnlockOnCondition(s.targetsHacked >= 20, "Mass Compromise");
            UnlockOnCondition(s.storyCompleted, "Story Complete");
            UnlockOnCondition(s.suspicion < 25f && s.day >= 14, "Cold Operator");
            UnlockOnCondition(s.money >= 10000, "Cashout");
            UnlockOnCondition(s.warningsFromPolice == 0 && s.day >= 14, "No Sirens");
            UnlockOnCondition(s.suspicion >= 90f && s.day >= 14, "Edge Survivor");
            UnlockOnCondition(s.fastSpendingEvents >= 2, "Flash Buyer");
            UnlockOnCondition(s.perfectHackStreak >= 5, "Unbroken Cipher");
            UnlockOnCondition(s.socialActionsToday >= 5, "Social Chameleon");

            s.unlockedAchievements = new List<string>(unlocked);
        }

        private void UnlockOnCondition(bool condition, string achievement)
        {
            if (condition)
            {
                unlocked.Add(achievement);
            }
        }
    }
}
