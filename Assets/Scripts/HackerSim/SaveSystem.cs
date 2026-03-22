using System.IO;
using UnityEngine;

namespace HackerSim
{
    public static class SaveSystem
    {
        private const string SaveFile = "hacker_sim_save.json";

        public static void Save(GameState state)
        {
            string path = Path.Combine(Application.persistentDataPath, SaveFile);
            File.WriteAllText(path, JsonUtility.ToJson(state, true));
        }

        public static bool TryLoad(out GameState state)
        {
            string path = Path.Combine(Application.persistentDataPath, SaveFile);
            if (!File.Exists(path))
            {
                state = null;
                return false;
            }

            state = JsonUtility.FromJson<GameState>(File.ReadAllText(path));
            return state != null;
        }

        public static void DeleteSave()
        {
            string path = Path.Combine(Application.persistentDataPath, SaveFile);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
