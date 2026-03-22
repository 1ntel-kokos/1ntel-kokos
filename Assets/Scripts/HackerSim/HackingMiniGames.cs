using UnityEngine;

namespace HackerSim
{
    public static class HackingMiniGames
    {
        public static bool RunPasswordCrack(float skill, float pressure)
        {
            float chance = Mathf.Clamp01(0.45f + skill - (pressure * 0.2f));
            return Random.value <= chance;
        }

        public static bool RunCodePuzzle(float skill, float stressPenalty)
        {
            float chance = Mathf.Clamp01(0.40f + skill - stressPenalty);
            return Random.value <= chance;
        }

        public static bool RunNetworkTraceEscape(float skill, float policePressure)
        {
            float chance = Mathf.Clamp01(0.35f + skill - policePressure);
            return Random.value <= chance;
        }

        public static bool RunTimedChallenge(float skill, float hardwareBonus)
        {
            float chance = Mathf.Clamp01(0.30f + skill + hardwareBonus);
            return Random.value <= chance;
        }
    }
}
