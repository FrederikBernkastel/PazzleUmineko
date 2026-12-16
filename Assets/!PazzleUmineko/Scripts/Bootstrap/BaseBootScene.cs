using UnityEngine;
using UnityEngine.SceneManagement;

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