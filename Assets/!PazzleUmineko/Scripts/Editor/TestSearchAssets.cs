using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "SystemSettings", menuName = "System/SystemSettings", order = 1)]
public class TestSearchAssets : ScriptableObject
{
    [SerializeField] private SceneAsset scene;

    [Button]
    public void PrintSceneDependencies()
    {
        if (!scene)
        {
            Debug.LogError("Нет активной сцены.");

            return;
        }

        string path = AssetDatabase.GetAssetPath(scene);

        string[] deps = AssetDatabase.GetDependencies(path, true);

        Debug.Log($"Зависимости сцены '{scene.name}':");

        foreach (var d in deps)
        {
            Debug.Log("- " + d);
        }
    }
}
