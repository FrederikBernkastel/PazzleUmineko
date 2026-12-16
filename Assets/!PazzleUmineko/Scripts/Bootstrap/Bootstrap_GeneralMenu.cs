using UnityEngine;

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