using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class SettingsPage : MonoBehaviour, IService
{
    [BoxGroup("General")]
    [SerializeField] private CanvasGroup targetSettingsPage;

    [BoxGroup("Buttons")]
    [SerializeField] private Button 
        buttonBack,
        buttonRevertDefault, 
        buttonApply, 
        buttonScreen, 
        buttonSound;

    [BoxGroup("SettingsScreen")]
    [SerializeField] private TMP_Dropdown 
        settingResolutionScreen, 
        settingVSync, 
        settingFullscreenMode, 
        settingFramerateLimit, 
        settingMonitor;
    [BoxGroup("SettingsScreen")]
    [SerializeField] private Slider settingBrightness;
    [BoxGroup("SettingsScreen")]
    [SerializeField] private TMP_Text brightnessText;

    [BoxGroup("SettingsSound")]
    [SerializeField] private Slider 
        settingMusic, 
        settingSFX;
    [BoxGroup("SettingsSound")]
    [SerializeField] private TMP_Text 
        musicText, 
        sfxText;

    [BoxGroup("ContentPages")]
    [SerializeField] private GameObject 
        targetScreen, 
        targetSound;

    public void Initialize()
    {
        buttonBack.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage"));
        buttonRevertDefault.onClick.AddListener(() => 
        {
            settingResolutionScreen.value = Settings.ResolutionScreen.DefaultValue.Index;
            settingVSync.value = Settings.VSync.DefaultValue.Index;
            settingFullscreenMode.value = Settings.FullscreenMode.DefaultValue.Index;
            settingFramerateLimit.value = Settings.FramerateLimit.DefaultValue.Index;
            settingMonitor.value = Settings.Monitor.DefaultValue.Index;
            settingBrightness.value = Settings.Brightness.DefaultValue;
            settingMusic.value = Settings.Music.DefaultValue;
            settingSFX.value = Settings.SFX.DefaultValue;
        });
        buttonApply.onClick.AddListener(() => 
        {
            if (settingResolutionScreen.value != Settings.ResolutionScreen.CurrentValue.Index)
            {
                Settings.ResolutionScreen.ApplySetting(Settings.ResolutionScreen.ListResolutions.First(u => u.Index == settingResolutionScreen.value).ComputerView);
                ServiceLocator.Get<Settings.SettingsData>().ResolutionScreen = 
                    Settings.ResolutionScreen.ListResolutions.First(u => u.Index == settingResolutionScreen.value).HumanView;
            }
            if (settingVSync.value != Settings.VSync.CurrentValue.Index)
            {
                Settings.VSync.ApplySetting(Settings.VSync.ListVSync.First(u => u.Index == settingVSync.value).ComputerView);
                ServiceLocator.Get<Settings.SettingsData>().VSync = 
                    Settings.VSync.ListVSync.First(u => u.Index == settingVSync.value).ComputerView;
            }
            if (settingFullscreenMode.value != Settings.FullscreenMode.CurrentValue.Index)
            {
                Settings.FullscreenMode.ApplySetting(Settings.FullscreenMode.ListFullScreenModes.First(u => u.Index == settingFullscreenMode.value).ComputerView);
                ServiceLocator.Get<Settings.SettingsData>().FullscreenMode = 
                    Settings.FullscreenMode.ListFullScreenModes.First(u => u.Index == settingFullscreenMode.value).ComputerView;
            }
            if (settingFramerateLimit.value != Settings.FramerateLimit.CurrentValue.Index)
            {
                Settings.FramerateLimit.ApplySetting(Settings.FramerateLimit.ListFramerateLimits.First(u => u.Index == settingFramerateLimit.value).ComputerView);
                ServiceLocator.Get<Settings.SettingsData>().FramerateLimit =
                    Settings.FramerateLimit.ListFramerateLimits.First(u => u.Index == settingFramerateLimit.value).ComputerView;
            }
            if (settingMonitor.value != Settings.Monitor.CurrentValue.Index)
            {
                Settings.Monitor.ApplySetting(Settings.Monitor.ListMonitors.First(u => u.Index == settingMonitor.value).Index);
                ServiceLocator.Get<Settings.SettingsData>().Monitor =
                    Settings.Monitor.ListMonitors.First(u => u.Index == settingMonitor.value).Index;
            }
            if (settingBrightness.value != Settings.Brightness.CurrentValue)
            {
                Settings.Brightness.ApplySetting(settingBrightness.value);
                ServiceLocator.Get<Settings.SettingsData>().Brightness = settingBrightness.value;
            }
            if (settingMusic.value != Settings.Music.CurrentValue)
            {
                Settings.Music.ApplySetting(settingMusic.value);
                ServiceLocator.Get<Settings.SettingsData>().Music = settingMusic.value;
            }
            if (settingSFX.value != Settings.SFX.CurrentValue)
            {
                Settings.SFX.ApplySetting(settingSFX.value);
                ServiceLocator.Get<Settings.SettingsData>().SFX = settingSFX.value;
            }

            FileManager.SaveDataAsync(
                Settings.PathSettingsFile, 
                Settings.NameSettingsFile, 
                Settings.FormatSettingsFile, 
                ServiceLocator.Get<Settings.SettingsData>()).Forget();
        });
        buttonScreen.onClick.AddListener(() => 
        {
            buttonScreen.GetComponent<TMP_Text>().color = buttonScreen.colors.highlightedColor;
            buttonSound.GetComponent<TMP_Text>().color = buttonSound.colors.normalColor;
            buttonScreen.interactable = false;
            buttonSound.interactable = true;
            targetScreen.SetActive(true);
            targetSound.SetActive(false);
        });
        buttonSound.onClick.AddListener(() => 
        {
            buttonSound.GetComponent<TMP_Text>().color = buttonSound.colors.highlightedColor;
            buttonScreen.GetComponent<TMP_Text>().color = buttonScreen.colors.normalColor;
            buttonSound.interactable = false;
            buttonScreen.interactable = true;
            targetScreen.SetActive(false);
            targetSound.SetActive(true);
        });

        settingResolutionScreen.ClearOptions();
        settingVSync.ClearOptions();
        settingFullscreenMode.ClearOptions();
        settingFramerateLimit.ClearOptions();
        settingMonitor.ClearOptions();

        settingResolutionScreen.AddOptions(Settings.ResolutionScreen.ListResolutions.Select(u => u.HumanView).ToList());
        settingVSync.AddOptions(Settings.VSync.ListVSync.Select(u => u.HumanView).ToList());
        settingFullscreenMode.AddOptions(Settings.FullscreenMode.ListFullScreenModes.Select(u => u.HumanView).ToList());
        settingFramerateLimit.AddOptions(Settings.FramerateLimit.ListFramerateLimits.Select(u => u.HumanView).ToList());
        settingMonitor.AddOptions(Settings.Monitor.ListMonitors.Select(u => u.HumanView).ToList());

        settingBrightness.onValueChanged.AddListener(u => brightnessText.text = ((int)(u * 100)) + "%");
        settingMusic.onValueChanged.AddListener(u => musicText.text = ((int)(u * 100)) + "%");
        settingSFX.onValueChanged.AddListener(u => sfxText.text = ((int)(u * 100)) + "%");
    }

    public void Dispose() { }
}

public partial class SettingsPage
{
    public class StateSettingsPage : FsmState
    {
        public Action EventEnterShow { get; set; } = delegate { };
        public Action EventExitShow { get; set; } = delegate { };
        public Action EventInitialize { get; set; } = delegate { };

        public StateSettingsPage(FSM fsm) : base(fsm) { }

        private protected override void Enter() => EventEnterShow();
        private protected override void Exit() => EventExitShow();
        private protected override void Initialize() => EventInitialize();
    }

    public FsmState CreateStateSettingsPage(FSM fsm)
    {
        StateSettingsPage state = new(fsm);

        state.EventEnterShow += () => 
        {
            targetSettingsPage.alpha = 1;

            targetSettingsPage.gameObject.SetActive(true);
        };
        
        state.EventEnterShow += () =>
        {
            settingResolutionScreen.value = Settings.ResolutionScreen.CurrentValue.Index;
            settingVSync.value = Settings.VSync.CurrentValue.Index;
            settingFullscreenMode.value = Settings.FullscreenMode.CurrentValue.Index;
            settingFramerateLimit.value = Settings.FramerateLimit.CurrentValue.Index;
            settingMonitor.value = Settings.Monitor.CurrentValue.Index;
            settingBrightness.value = Settings.Brightness.DefaultValue;
            settingMusic.value = Settings.Music.DefaultValue;
            settingSFX.value = Settings.SFX.DefaultValue;

            buttonScreen.GetComponent<TMP_Text>().color = buttonScreen.colors.highlightedColor;
            buttonSound.GetComponent<TMP_Text>().color = buttonSound.colors.normalColor;
            buttonScreen.interactable = false;
            buttonSound.interactable = true;
            targetScreen.SetActive(true);
            targetSound.SetActive(false);
        };

        state.EventExitShow += () =>
        {
            targetSettingsPage.alpha = 0;

            targetSettingsPage.gameObject.SetActive(false);
        };

        state.EventInitialize += () =>
        {
            targetSettingsPage.alpha = 0;

            targetSettingsPage.gameObject.SetActive(false);
        };

        return state;
    }
}