using System.Collections.Generic;

namespace HackerSim
{
    public static class MissionDatabase
    {
        public static List<Mission> BuildCoreMissions()
        {
            return new List<Mission>
            {
                new("m1", "Steal ad analytics dump", MissionType.DataTheft, 450, 0.20f, 12f, 3f, "Low-level warm-up from the crew."),
                new("m2", "Crack HR payroll node", MissionType.CorporateHack, 900, 0.40f, 20f, 8f, "High-value employee records."),
                new("m3", "Forge premium identities", MissionType.IdentityFraud, 700, 0.35f, 16f, 6f, "Create three synthetic identities."),
                new("m4", "Spear-phish executive assistant", MissionType.Phishing, 1200, 0.50f, 25f, 11f, "Social engineering challenge."),
                new("m5", "Acquire blackmail collateral", MissionType.Blackmail, 1600, 0.65f, 35f, 18f, "Dangerous but huge payout."),
                new("m6", "Night train telecom reroute", MissionType.CorporateHack, 1800, 0.70f, 38f, 20f, "Critical infrastructure intrusion."),
                new("m7", "Exfiltrate audit archive", MissionType.DataTheft, 2200, 0.75f, 42f, 23f, "Potentially career-defining job."),
            };
        }
    }
}
