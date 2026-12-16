using UnityEngine;

public class Bootstrap_LoadingScreen : MonoBehaviour
{
    private void Start()
    {
        GetComponentInChildren<LoadingScreen>()?.Register().Initialize();
    }

    private void OnDestroy()
    {
        GetComponentInChildren<LoadingScreen>()?.Unregister().Dispose();
    }
}
