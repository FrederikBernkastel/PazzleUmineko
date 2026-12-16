using UnityEngine;

public class Bootstrap_PazzleGameplay : BaseBootScene
{
    private protected override string NameScene => Consts.SCENE_PAZZLE_GAMEPLAY;

    [SerializeField] private SpriteRenderer endImage;
    [SerializeField] private GameObject targetImage;
    [SerializeField] private Transform storageTargetImage;

    private protected override void Initialize()
    {
        foreach (var s in FindObjectsByType<Canvas>())
        {
            s.worldCamera = ServiceLocator.Get<GlobalStorage>().MainCamera;
        }

        GetComponentInChildren<Game>()?.Register().Initialize();
        GetComponentInChildren<FinishWindow>()?.Register().Initialize();
        GetComponentInChildren<QuickMenu>()?.Register().Initialize();
        GetComponentInChildren<GameStorage>()?.Register().Initialize();
        GetComponentInChildren<TimeTip>()?.Register().Initialize();
        GetComponentInChildren<PoolPazzle>()?.Register().Initialize();
        GetComponentInChildren<PazzleBoard>()?.Register().Initialize();
        GetComponentInChildren<DragAndDrop>()?.Register().Initialize();

        endImage.sprite = Helper.TextureToSprite(ServiceLocator.Get<GlobalStorage>().CurrentLevel.endImage);

        GameObject.Destroy(targetImage);
        var temp = GameObject.Instantiate(ServiceLocator.Get<GlobalStorage>().CurrentLevel.psdImage, storageTargetImage);

        foreach (Transform s in temp.transform)
        {
            s.GetComponent<SpriteRenderer>().color = new();
        }

        temp.transform.localPosition = new(0, -5.42f, 0);

#if UNITY_EDITOR
        ServiceLocator.Get<Keys>().DebugActionEnd.Enable();
        ServiceLocator.Get<Keys>().DebugActionEnd.started += DebugActionEnd_started;
#endif

        ServiceLocator.Get<GameStorage>().LoadPosition(temp.transform);
    }

    private void DebugActionEnd_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Game.ActionEnd();
    }

    private protected override void Dispose()
    {
        GetComponentInChildren<Game>()?.Unregister().Dispose();
        GetComponentInChildren<FinishWindow>()?.Unregister().Dispose();
        GetComponentInChildren<QuickMenu>()?.Unregister().Dispose();
        GetComponentInChildren<GameStorage>()?.Unregister().Dispose();
        GetComponentInChildren<TimeTip>()?.Unregister().Dispose();
        GetComponentInChildren<PoolPazzle>()?.Unregister().Dispose();
        GetComponentInChildren<PazzleBoard>()?.Unregister().Dispose();
        GetComponentInChildren<DragAndDrop>()?.Unregister().Dispose();

#if UNITY_EDITOR
        ServiceLocator.Get<Keys>().DebugActionEnd.started -= DebugActionEnd_started;
#endif
    }
}