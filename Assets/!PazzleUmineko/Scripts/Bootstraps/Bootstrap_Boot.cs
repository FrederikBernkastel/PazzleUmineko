using Cysharp.Threading.Tasks;
using System.Linq;
using UnityEngine;

public class Bootstrap_Boot : MonoBehaviour
{
    private async void Start()
    {
        Settings.SettingsData settingsData;

        if (FileManager.IsExistFile(
            Settings.PathSettingsFile,
            Settings.NameSettingsFile,
            Settings.FormatSettingsFile))
        {
            settingsData = (await FileManager.LoadDataAsync<Settings.SettingsData>(
                Settings.PathSettingsFile,
                Settings.NameSettingsFile,
                Settings.FormatSettingsFile)).Register();
        }
        else
        {
            settingsData = Settings.CreateDefaultSettingsData();

            await FileManager.SaveDataAsync(
                Settings.PathSettingsFile,
                Settings.NameSettingsFile,
                Settings.FormatSettingsFile,
                settingsData.Register());
        }

        GetComponentInChildren<GlobalStorage>()?.Register().Initialize();
        GetComponentInChildren<Keys>()?.Register().Initialize();
        GetComponentInChildren<AnimationBackground>()?.Register().Initialize();

        Settings.ResolutionScreen.ApplySetting(Settings.ResolutionScreen.ListResolutions.First(u => u.HumanView == settingsData.ResolutionScreen).ComputerView);
        Settings.VSync.ApplySetting(settingsData.VSync);
        Settings.FullscreenMode.ApplySetting(settingsData.FullscreenMode);
        Settings.FramerateLimit.ApplySetting(settingsData.FramerateLimit);
        Settings.Monitor.ApplySetting(settingsData.Monitor);
        Settings.Brightness.ApplySetting(settingsData.Brightness);
        Settings.Music.ApplySetting(settingsData.Music);
        Settings.SFX.ApplySetting(settingsData.SFX);

        SwitchesScenes.BootToMenu().Forget();
    }

    private void OnDestroy()
    {
        GetComponentInChildren<AnimationBackground>()?.Unregister().Dispose();
        GetComponentInChildren<GlobalStorage>()?.Unregister().Dispose();
        GetComponentInChildren<Keys>()?.Unregister().Dispose();
    }
}
