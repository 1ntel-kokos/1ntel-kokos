using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HackerSim
{
    public class DesktopUIController : MonoBehaviour
    {
        [SerializeField] private HackerGameManager game;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text dayText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text suspicionText;
        [SerializeField] private TMP_Text stressText;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private TMP_Text cheatBanner;
        [SerializeField] private Slider suspicionSlider;
        [SerializeField] private Slider stressSlider;

        private void Update()
        {
            if (game == null) return;

            var s = game.State;
            clockText.text = s.GetClockString();
            dayText.text = $"DAY {s.day}";
            moneyText.text = $"${s.money}";
            suspicionText.text = $"Suspicion {s.suspicion:0}";
            stressText.text = $"Stress {s.stress:0}";
            suspicionSlider.value = s.suspicion / 100f;
            stressSlider.value = s.stress / 100f;
            cheatBanner.gameObject.SetActive(s.cheatsEnabled);
            cheatBanner.text = "CHEAT MODE ENABLED - Achievements Disabled";

            if (game.GameOver)
                endingText.text = $"ENDING: {game.CurrentEnding}";
        }

        public void OnWake() => game.AlarmWakeUp(false);
        public void OnSnooze() => game.AlarmWakeUp(true);
        public void OnRunMission1() => game.RunMission(0);
        public void OnRunMission2() => game.RunMission(1);
        public void OnUseChattr() => game.UseApp(AppType.Chattr);
        public void OnUseInstaPic() => game.UseApp(AppType.InstaPic);
        public void OnUseQuickTok() => game.UseApp(AppType.QuickTok);
        public void OnUseFindIt() => game.UseApp(AppType.FindIt);
        public void OnUseFacePage() => game.UseApp(AppType.FacePage);
        public void OnUseMusic() => game.UseApp(AppType.Music);
        public void OnUseSecurity() => game.UseApp(AppType.SecurityTools);
        public void OnUseFunApps() => game.UseApp(AppType.FunApps);
        public void OnBuyVpn() => game.TryPurchaseUpgrade("vpn-pro", 1100);
        public void OnBuyCleaner() => game.TryPurchaseUpgrade("auto-log-cleaner", 1700);
        public void OnBuyTerminal() => game.TryPurchaseUpgrade("terminal-mk2", 1300);
        public void OnBuySSD() => game.TryPurchaseUpgrade("ssd-overclock", 900);
        public void OnSave() => game.SaveGame();
        public void OnLoad() => game.LoadGame();
        public void OnNewStory() => game.StartNewGame(false);
        public void OnNewEndless() => game.StartNewGame(true);
        public void OnToggleCheat(bool enabled) => game.ToggleCheats(enabled);
        public void OnChooseKingpin() => game.MakeStoryChoice("kingpin");
        public void OnChooseWhistleblower() => game.MakeStoryChoice("whistleblower");
        public void OnChooseLayLow() => game.MakeStoryChoice("lay-low");
    }
}
