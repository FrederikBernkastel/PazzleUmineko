using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Settings
{
#if UNITY_EDITOR
    public static string PathSettingsFile { get; } = Path.Combine(Application.dataPath, "Saves");
    public static string NameSettingsFile { get; } = "settings";
    public static string FormatSettingsFile { get; } = "json";
#else
    public static string PathSettingsFile { get; } = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName), "Saves");
    public static string NameSettingsFile { get; } = "settings";
    public static string FormatSettingsFile { get; } = "json";
#endif

    public static SettingResolutionScreen ResolutionScreen { get; private set; } = new();
    public static SettingVSync VSync { get; private set; } = new();
    public static SettingFullscreenMode FullscreenMode { get; private set; } = new();
    public static SettingFramerateLimit FramerateLimit { get; private set; } = new();
    public static SettingMonitor Monitor { get; private set; } = new();
    public static SettingBrightness Brightness { get; private set; } = new();
    public static SettingMusic Music { get; private set; } = new();
    public static SettingSFX SFX { get; private set; } = new();

    [RuntimeInitializeOnLoadMethod]
    static void ClearFields()
    {
        ResolutionScreen = new();
        VSync = new();
        FullscreenMode = new();
        FramerateLimit = new();
        Monitor = new();
        Brightness = new();
        Music = new();
        SFX = new();
    }

    public struct SettingView<T>
    {
        public T ComputerView;
        public string HumanView;
        public int Index;
    }

    public class SettingResolutionScreen
    {
        public IReadOnlyCollection<SettingView<Resolution>> ListResolutions => listResolutions;

        private List<SettingView<Resolution>> listResolutions { get; }

        public SettingView<Resolution> DefaultValue => listResolutions[^1];
        public SettingView<Resolution> CurrentValue => listResolutions.First(u => u.HumanView == ServiceLocator.Get<SettingsData>().ResolutionScreen);

        public SettingResolutionScreen()
        {
            listResolutions = Screen.resolutions.Select((u, e) => new SettingView<Resolution>() 
            {
                ComputerView = u,
                HumanView = u.ToString(),
                Index = e,
            }).ToList();
        }

        public void ApplySetting(Resolution value)
        {
            Screen.SetResolution(
                value.width,
                value.height,
                Screen.fullScreenMode,
                value.refreshRateRatio);
        }
    }

    public class SettingVSync
    {
        public IReadOnlyCollection<SettingView<int>> ListVSync => listVSync;

        private List<SettingView<int>> listVSync { get; }

        public SettingView<int> DefaultValue => listVSync[0];
        public SettingView<int> CurrentValue => listVSync.First(u => u.ComputerView == ServiceLocator.Get<SettingsData>().VSync);

        public SettingVSync()
        {
            listVSync = new()
            { 
                new()
                {
                    ComputerView = 0,
                    HumanView = "Отключить",
                    Index = 0,
                },
                new()
                {
                    ComputerView = 1,
                    HumanView = "Включить",
                    Index = 1,
                },
            };
        }

        public void ApplySetting(int value)
        {
            QualitySettings.vSyncCount = value;

            Debug.Log("VSYNC = " + QualitySettings.vSyncCount);
        }
    }

    public class SettingFullscreenMode
    {
        public IReadOnlyCollection<SettingView<FullScreenMode>> ListFullScreenModes => listFullScreenModes;

        private List<SettingView<FullScreenMode>> listFullScreenModes { get; }

        public SettingView<FullScreenMode> DefaultValue => listFullScreenModes[^1];
        public SettingView<FullScreenMode> CurrentValue => listFullScreenModes.First(u => u.ComputerView == ServiceLocator.Get<SettingsData>().FullscreenMode);

        public SettingFullscreenMode()
        {
            listFullScreenModes = new()
            {
                new()
                {
                    ComputerView = FullScreenMode.ExclusiveFullScreen,
                    HumanView = "Эксклюзивный полноэкранный режим",
                    Index = 0,
                },
                new()
                {
                    ComputerView = FullScreenMode.FullScreenWindow,
                    HumanView = "Полноэкранный режим",
                    Index = 1,
                },
                new()
                {
                    ComputerView = FullScreenMode.Windowed,
                    HumanView = "Оконный режим",
                    Index = 2,
                },
            };
        }

        public void ApplySetting(FullScreenMode value)
        {
            Screen.fullScreenMode = value;
        }
    }

    public class SettingFramerateLimit
    {
        public IReadOnlyCollection<SettingView<int>> ListFramerateLimits => listFramerateLimits;

        private List<SettingView<int>> listFramerateLimits { get; }

        public SettingView<int> DefaultValue => listFramerateLimits[0];
        public SettingView<int> CurrentValue => listFramerateLimits.First(u => u.ComputerView == ServiceLocator.Get<SettingsData>().FramerateLimit);

        public SettingFramerateLimit()
        {
            listFramerateLimits = new()
            {
                new()
                {
                    ComputerView = 0,
                    HumanView = "Неограниченно",
                    Index = 0,
                },
                new()
                {
                    ComputerView = 30,
                    HumanView = "30",
                    Index = 1,
                },
                new()
                {
                    ComputerView = 60,
                    HumanView = "60",
                    Index = 2,
                },
                new()
                {
                    ComputerView = 75,
                    HumanView = "75",
                    Index = 3,
                },
                new()
                {
                    ComputerView = 90,
                    HumanView = "90",
                    Index = 4,
                },
                new()
                {
                    ComputerView = 120,
                    HumanView = "120",
                    Index = 5,
                },
                new()
                {
                    ComputerView = 144,
                    HumanView = "144",
                    Index = 6,
                },
            };
        }

        public void ApplySetting(int value)
        {
            Application.targetFrameRate = value;
        }
    }

    public class SettingMonitor
    {
        public IReadOnlyCollection<SettingView<Display>> ListMonitors => listMonitors;

        private List<SettingView<Display>> listMonitors { get; }

        public SettingView<Display> DefaultValue => listMonitors[0];
        public SettingView<Display> CurrentValue => listMonitors.First(u => u.Index == ServiceLocator.Get<SettingsData>().Monitor);

        public SettingMonitor()
        {
            listMonitors = Display.displays.Select((u, e) => new SettingView<Display>()
            {
                ComputerView = u,
                HumanView = u.ToString(),
                Index = e,
            }).ToList();

            for (int i = 1; i < Display.displays.Length; i++)
            {
                Display.displays[i].Activate();
            }
        }

        public void ApplySetting(int value)
        {
            ServiceLocator.Get<GlobalStorage>().MainCamera.targetDisplay = value;
            ServiceLocator.Get<GlobalStorage>().BackCamera.targetDisplay = value;
        }
    }

    public class SettingBrightness
    {
        public float DefaultValue => 0.5f;
        public float CurrentValue => ServiceLocator.Get<SettingsData>().Brightness;

        public void ApplySetting(float value)
        {
            Screen.brightness = value;
        }
    }

    public class SettingMusic
    {
        public float DefaultValue => 1f;
        public float CurrentValue => ServiceLocator.Get<SettingsData>().Music;

        public void ApplySetting(float value)
        {
            //float dB = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
            //ServiceLocator.Get<GlobalStorage>().AudioMixer.SetFloat("MusicVolume", dB);
        }
    }

    public class SettingSFX
    {
        public float DefaultValue => 1f;
        public float CurrentValue => ServiceLocator.Get<SettingsData>().SFX;

        public void ApplySetting(float value)
        {
            //float dB = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
            //ServiceLocator.Get<GlobalStorage>().AudioMixer.SetFloat("SFXVolume", dB);
        }
    }

    public static SettingsData CreateDefaultSettingsData()
    {
        return new()
        {
            ResolutionScreen = ResolutionScreen.DefaultValue.HumanView,
            VSync = VSync.DefaultValue.ComputerView,
            FullscreenMode = FullscreenMode.DefaultValue.ComputerView,
            FramerateLimit = FramerateLimit.DefaultValue.ComputerView,
            Monitor = Monitor.DefaultValue.Index,
            Brightness = Brightness.DefaultValue,
            Music = Music.DefaultValue,
            SFX = SFX.DefaultValue,
        };
    }

    [Serializable]
    public class SettingsData : IService
    {
        public string ResolutionScreen;
        public int VSync;
        public FullScreenMode FullscreenMode;
        public int FramerateLimit;
        public int Monitor;
        public float Brightness;
        public float Music;
        public float SFX;
    }
}