using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class TimeTip : MonoBehaviour, IService
{
    #region Fields

    [SerializeField] private float delay = 1f;
    [SerializeField] private float duration = 1f;

    [SerializeField] private LayerMask layerMask;

    [SerializeField] private SpriteRenderer baseRenderer;

    private Sequence tempSequence; 

    #endregion

    #region Initialize/Dispose

    public void Initialize()
    {
        tempSequence = DOTween.Sequence()
            .Append(baseRenderer.DOFade(1, duration).From(0))
            .AppendInterval(delay)
            .Append(baseRenderer.DOFade(0, duration).From(1))
            .SetAutoKill(false);

        var temp_color = baseRenderer.color; temp_color.a = 0; baseRenderer.color = temp_color;

        ServiceLocator.Get<Keys>().ToggleTip.started += MousePressed;

        Game.CallbackEnterPlay += CallbackEnterPlay;
        Game.CallbackExitPlay += CallbackExitPlay;
        Game.CallbackEnterNoPlay += CallbackEnterNoPlay;
    }

    public void Dispose()
    {
        ServiceLocator.Get<Keys>().ToggleTip.started -= MousePressed;

        Game.CallbackEnterPlay -= CallbackEnterPlay;
        Game.CallbackExitPlay -= CallbackExitPlay;
        Game.CallbackEnterNoPlay -= CallbackEnterNoPlay;
    } 

    #endregion

    #region Callbacks

    private void CallbackEnterPlay()
    {
        ServiceLocator.Get<Keys>().ToggleTip.Enable();
    }
    private void CallbackExitPlay()
    {
        ServiceLocator.Get<Keys>().ToggleTip.Disable();
    }
    private void CallbackEnterNoPlay()
    {
        ServiceLocator.Get<Keys>().ToggleTip.Disable();
    } 

    private void MousePressed(InputAction.CallbackContext context)
    {
        Ray ray = ServiceLocator.Get<GlobalStorage>().MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, float.MaxValue, layerMask))
        {
            if (!tempSequence.IsPlaying())
            {
                tempSequence.Restart();
            }
        }
    }

    #endregion
}
