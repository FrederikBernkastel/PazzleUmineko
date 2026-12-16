using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class EntryPointSceneAutoLoader
{
    private const string MenuPath = "PlayFromBootstrap/Enabled";
    private const string PlayFromBootstrapKey = "PlayFromBootstrapKey";
    private const int BootSceneIndex = 0;

    static EntryPointSceneAutoLoader()
    {
        if (EditorPrefs.GetBool(PlayFromBootstrapKey) && EditorBuildSettings.globalScenes.Length != 0)
        {
            EditorSceneManager.playModeStartScene =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.globalScenes[BootSceneIndex].path);
        }
        else
        {
            EditorSceneManager.playModeStartScene = null;
        }
    }

    [MenuItem(MenuPath)]
    private static void Toogle()
    {
        bool result = EditorPrefs.GetBool(PlayFromBootstrapKey);

        EditorPrefs.SetBool(PlayFromBootstrapKey, !result);

        if (!result && EditorBuildSettings.globalScenes.Length != 0)
        {
            EditorSceneManager.playModeStartScene =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes[BootSceneIndex].path);
        }
        else
        {
            EditorSceneManager.playModeStartScene = null;
        }
    }

    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate()
    {
        UnityEditor.Menu.SetChecked(MenuPath, EditorPrefs.GetBool(PlayFromBootstrapKey));

        return true;
    }
}
