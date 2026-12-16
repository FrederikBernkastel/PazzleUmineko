using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap_GeneralMenu : BaseBootScene
{
    private protected override string NameScene => Consts.SCENE_GENERAL_MENU;
    
    private protected override void Initialize()
    {
        foreach (var s in FindObjectsByType<Canvas>())
        {
            s.worldCamera = ServiceLocator.Get<GlobalStorage>().MainCamera;
        }

        GetComponentInChildren<Menu>()?.Initialize();
    }

    private protected override void Dispose()
    {
        GetComponentInChildren<Menu>()?.Dispose();
    }
}

public abstract class BaseBootScene : MonoBehaviour
{
    private protected abstract void Initialize();
    private protected abstract void Dispose();

    private protected abstract string NameScene { get; }
    
    private void Start()
    {
        var scene = SceneManager.GetActiveScene();

        SceneManager.SetActiveScene(SceneManager.GetSceneByName(NameScene));

        Initialize();

        SceneManager.SetActiveScene(scene);
    }

    private void OnDestroy()
    {
        Dispose();
    }
}