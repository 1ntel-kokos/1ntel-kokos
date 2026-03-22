using System;

namespace HackerSim
{
    [Serializable]
    public class Mission
    {
        public string id;
        public string title;
        public MissionType type;
        public int reward;
        public float risk;
        public float suspicionOnFail;
        public float suspicionOnSuccess;
        public string narrative;

        public Mission(string id, string title, MissionType type, int reward, float risk, float suspicionOnFail, float suspicionOnSuccess, string narrative)
        {
            this.id = id;
            this.title = title;
            this.type = type;
            this.reward = reward;
            this.risk = risk;
            this.suspicionOnFail = suspicionOnFail;
            this.suspicionOnSuccess = suspicionOnSuccess;
            this.narrative = narrative;
        }
    }
}
