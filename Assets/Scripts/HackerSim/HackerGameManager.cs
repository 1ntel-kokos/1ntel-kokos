using System.Collections.Generic;
using UnityEngine;

namespace HackerSim
{
    public class HackerGameManager : MonoBehaviour
    {
        [Header("Clock")]
        [SerializeField] private float realSecondsPerGameMinute = 0.35f;
        [SerializeField] private bool autoTick = true;

        [Header("Runtime")]
        [SerializeField] private GameState state = new();

        public GameState State => state;
        public bool GameOver { get; private set; }
        public EndingType CurrentEnding { get; private set; }

        private readonly AchievementSystem achievements = new();
        private UpgradeSystem upgrades = new();
        private List<Mission> missionPool;
        private float tickTimer;

        private void Awake()
        {
            missionPool = MissionDatabase.BuildCoreMissions();
            BootstrapInbox();
        }

        private void Update()
        {
            if (GameOver || !autoTick) return;

            tickTimer += Time.deltaTime;
            if (tickTimer >= realSecondsPerGameMinute)
            {
                tickTimer = 0f;
                AdvanceMinute();
            }
        }

        public void StartNewGame(bool endless = false)
        {
            state = new GameState { endlessMode = endless };
            upgrades = new UpgradeSystem();
            missionPool = MissionDatabase.BuildCoreMissions();
            GameOver = false;
            CurrentEnding = EndingType.None;
            BootstrapInbox();
        }

        public void LoadGame()
        {
            if (SaveSystem.TryLoad(out GameState loaded))
            {
                state = loaded;
                GameOver = false;
                CurrentEnding = EndingType.None;
            }
        }

        public void SaveGame() => SaveSystem.Save(state);

        public void ToggleCheats(bool enabled) => state.cheatsEnabled = enabled;

        public void AlarmWakeUp(bool snooze)
        {
            if (state.minuteOfDay > 6 * 60 + 2) return;
            state.alarmSnoozed = snooze;
            if (snooze)
            {
                state.minuteOfDay += 20;
                state.stress += 5;
            }
            state.emailInbox.Add("System: Boot sequence initiated.");
        }

        public void UseApp(AppType app)
        {
            if (!state.IsActiveTime || GameOver) return;

            switch (app)
            {
                case AppType.Chattr:
                case AppType.InstaPic:
                case AppType.QuickTok:
                case AppType.FacePage:
                    state.socialActionsToday++;
                    state.suspicion -= 1.5f;
                    state.stress -= 2f;
                    if (state.socialActionsToday > 8) state.suspicion += 6f;
                    break;
                case AppType.FindIt:
                    state.suspicion -= 0.5f;
                    break;
                case AppType.Music:
                    state.stress -= 8f;
                    state.suspicion -= 1f;
                    break;
                case AppType.SecurityTools:
                    float security = 3f + (upgrades.SecurityBonus * 15f);
                    state.suspicion -= security;
                    state.logCleanupMissed = false;
                    break;
                case AppType.FunApps:
                    state.stress -= 3f;
                    state.minuteOfDay += 10;
                    break;
                case AppType.Shop:
                case AppType.Email:
                case AppType.Terminal:
                default:
                    break;
            }

            ClampVitals();
        }

        public bool TryPurchaseUpgrade(string id, int cost)
        {
            bool ok = upgrades.Buy(state, id, cost);
            if (ok && state.money > 10000) state.suspicion += 8f;
            ClampVitals();
            return ok;
        }

        public bool RunMission(int index)
        {
            if (index < 0 || index >= missionPool.Count || !state.IsActiveTime || GameOver) return false;

            Mission m = missionPool[index];
            float policePressure = GetPolicePressure();
            float skill = upgrades.HackSkillBonus + (state.stress < 50 ? 0.08f : -0.05f);

            bool success = HackingMiniGames.RunPasswordCrack(skill, policePressure)
                && HackingMiniGames.RunCodePuzzle(skill, state.stress / 200f)
                && HackingMiniGames.RunNetworkTraceEscape(skill, policePressure)
                && HackingMiniGames.RunTimedChallenge(skill, upgrades.HardwareBonus);

            if (state.cheatsEnabled) success = true;

            if (success)
            {
                state.money += m.reward;
                state.suspicion += m.suspicionOnSuccess + (m.risk * 3f);
                state.missionsCompleted++;
                state.targetsHacked++;
                state.perfectHackStreak++;
                state.flawlessHacks++;
                state.missionHistory.Add($"SUCCESS: {m.title}");
            }
            else
            {
                state.suspicion += m.suspicionOnFail + (m.risk * 8f);
                state.stress += 12f;
                state.missionsFailed++;
                state.perfectHackStreak = 0;
                state.missionHistory.Add($"FAIL: {m.title}");
                if (Random.value < 0.2f + m.risk) state.majorMistakeTriggered = true;
            }

            if (m.reward > 1500) state.suspicion += 3f;
            state.minuteOfDay += 60;

            TriggerStoryDecisions();
            ClampVitals();
            CheckEndCondition();
            return success;
        }

        public void MakeStoryChoice(string choice)
        {
            switch (choice)
            {
                case "whistleblower":
                    state.whistleblowerChoice = true;
                    state.suspicion -= 10f;
                    break;
                case "kingpin":
                    state.kingpinPath = true;
                    state.suspicion += 12f;
                    break;
                case "lay-low":
                    state.suspicion -= 6f;
                    state.money -= 200;
                    break;
                case "accept-betrayal-risk":
                    if (Random.value < 0.25f) state.betrayedByGroup = true;
                    state.money += 800;
                    break;
            }
            ClampVitals();
            CheckEndCondition();
        }

        private void AdvanceMinute()
        {
            state.minuteOfDay++;

            if (state.minuteOfDay % 90 == 0 && state.socialActionsToday == 0)
                state.suspicion += 1.5f;

            if (state.minuteOfDay % 120 == 0)
                state.stress += 1.5f;

            if (state.IsDayOver)
                EndDay();

            ClampVitals();
            achievements.Evaluate(state);
            CheckEndCondition();
        }

        private void EndDay()
        {
            state.day++;
            state.minuteOfDay = 6 * 60;
            state.socialActionsToday = 0;
            state.daysWithoutWarning = state.warningsFromPolice == 0 ? state.daysWithoutWarning + 1 : 0;

            if (!upgrades.Has("auto-log-cleaner") && Random.value < 0.25f)
                state.logCleanupMissed = true;

            if (state.day >= 5 && Random.value < 0.35f)
            {
                state.emailInbox.Add("Police Scanner: Suspicious activity detected in your district.");
                state.warningsFromPolice++;
            }

            if (state.day > 14 && !state.endlessMode)
            {
                state.storyCompleted = true;
                CheckEndCondition();
            }
        }

        private float GetPolicePressure()
        {
            PoliceState stateNow = state.day switch
            {
                <= 4 => PoliceState.Passive,
                <= 9 => PoliceState.Tracking,
                _ => PoliceState.Aggressive
            };

            return stateNow switch
            {
                PoliceState.Passive => 0.05f,
                PoliceState.Tracking => 0.13f,
                _ => state.cheatsEnabled ? 0.08f : 0.23f
            };
        }

        private void TriggerStoryDecisions()
        {
            if (state.day == 6 && !state.emailInbox.Contains("Crew Poll: We can expand operations. Reply kingpin/lay-low."))
                state.emailInbox.Add("Crew Poll: We can expand operations. Reply kingpin/lay-low.");

            if (state.day == 10 && !state.emailInbox.Contains("Anonymous tip line requests proof against your own crew."))
                state.emailInbox.Add("Anonymous tip line requests proof against your own crew.");

            if (state.day == 12 && Random.value < 0.18f)
                state.betrayedByGroup = true;
        }

        private void BootstrapInbox()
        {
            state.emailInbox.Clear();
            state.emailInbox.Add("Welcome to NullSector. Survive 14 days and keep the heat down.");
            state.emailInbox.Add("Trap Warning: Never open links from obvious spam addresses.");
        }

        private void CheckEndCondition()
        {
            EndingType e = EndingEvaluator.Evaluate(state);
            if (e == EndingType.None || (state.endlessMode && state.suspicion < 100f)) return;
            CurrentEnding = e;
            GameOver = true;
        }

        private void ClampVitals()
        {
            state.suspicion = Mathf.Clamp(state.suspicion, 0f, 100f);
            state.stress = Mathf.Clamp(state.stress, 0f, 100f);
            if (state.money < 0) state.money = 0;
        }
    }
}
