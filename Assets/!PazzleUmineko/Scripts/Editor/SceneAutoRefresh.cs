using UnityEditor;

public class SceneAutoRefresh : AssetPostprocessor
{
    private static SceneSwitchWindow _list;

    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        // Если окно открыто — обновляем список сцен
        _list = _list ?? (SceneSwitchWindow)EditorWindow.GetWindow(typeof(SceneSwitchWindow));
        if (_list != null)
        {
            _list.RefreshList();
        }
    }
}
