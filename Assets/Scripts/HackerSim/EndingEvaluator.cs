namespace HackerSim
{
    public static class EndingEvaluator
    {
        public static EndingType Evaluate(GameState s)
        {
            if (s.suspicion >= 100f) return EndingType.Arrested;
            if (s.majorMistakeTriggered) return EndingType.TrackedDown;
            if (s.betrayedByGroup) return EndingType.Betrayed;
            if (s.logCleanupMissed && s.day >= 12) return EndingType.DigitalTrace;

            if (s.day < 14 && !s.endlessMode) return EndingType.None;

            if (s.kingpinPath && s.money >= 15000 && s.missionsCompleted >= 9) return EndingType.Kingpin;
            if (s.whistleblowerChoice) return EndingType.Whistleblower;
            if (s.missionsCompleted <= 2 && s.suspicion < 25f) return EndingType.Paranoia;

            if (s.missionsCompleted >= 8 && s.suspicion <= 40f) return EndingType.CleanEscape;
            if (s.suspicion <= 15f && s.warningsFromPolice == 0) return EndingType.Ghost;

            if (s.stress >= 95f) return EndingType.Burnout;
            if (s.missionsCompleted <= 3) return EndingType.SmallFish;
            if (s.missionsCompleted >= 5 && s.suspicion <= 60f) return EndingType.DoubleLife;

            return EndingType.SmallFish;
        }
    }
}
