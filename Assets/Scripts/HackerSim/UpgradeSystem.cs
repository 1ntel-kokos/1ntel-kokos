using System.Collections.Generic;

namespace HackerSim
{
    public class UpgradeSystem
    {
        private readonly HashSet<string> purchased = new();

        public float HackSkillBonus { get; private set; }
        public float SecurityBonus { get; private set; }
        public float HardwareBonus { get; private set; }

        public bool Buy(GameState state, string id, int cost)
        {
            if (purchased.Contains(id) || state.money < cost) return false;

            state.money -= cost;
            purchased.Add(id);
            if (cost >= 2000) state.fastSpendingEvents++;

            switch (id)
            {
                case "terminal-mk2": HackSkillBonus += 0.12f; break;
                case "vpn-pro": SecurityBonus += 0.15f; break;
                case "auto-log-cleaner": SecurityBonus += 0.2f; break;
                case "ssd-overclock": HardwareBonus += 0.1f; break;
                case "studio-headphones": HackSkillBonus += 0.05f; break;
            }

            return true;
        }

        public bool Has(string id) => purchased.Contains(id);
    }
}
