using System;
using System.Collections.Generic;

namespace HackerSim
{
    [Serializable]
    public class GameState
    {
        public int day = 1;
        public int minuteOfDay = 6 * 60;
        public float suspicion = 10f;
        public float stress = 20f;
        public int money = 500;
        public bool alarmSnoozed;
        public bool endlessMode;
        public bool storyCompleted;
        public bool cheatsEnabled;
        public int warningsFromPolice;
        public int missionsCompleted;
        public int missionsFailed;
        public int flawlessHacks;
        public int targetsHacked;
        public int perfectHackStreak;
        public int daysWithoutWarning;
        public int fastSpendingEvents;
        public int socialActionsToday;
        public bool logCleanupMissed;
        public bool betrayedByGroup;
        public bool majorMistakeTriggered;
        public bool whistleblowerChoice;
        public bool kingpinPath;
        public List<string> unlockedAchievements = new();
        public List<string> emailInbox = new();
        public List<string> missionHistory = new();

        public bool IsActiveTime => minuteOfDay >= 6 * 60 && minuteOfDay < 21 * 60;
        public bool IsDayOver => minuteOfDay >= 21 * 60;

        public string GetClockString()
        {
            int h = minuteOfDay / 60;
            int m = minuteOfDay % 60;
            return $"{h:00}:{m:00}";
        }
    }
}
