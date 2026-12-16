using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PoolPazzle : MonoBehaviour, ISpace<Transform>, IService, ISaveObject
{
    #region Fields

    [SerializeField] private CanvasGroup targetCanvasGroup;
    [SerializeField] private GraphicRaycaster targetCanvasRaycaster;
    [SerializeField] private LayoutGroup targetLayoutGroup;

    [SerializeField] private float durationOpen;
    [SerializeField] private float durationAnimSelected = 1f;

    [SerializeField] private Transform storagePazzle;
    [SerializeField] public Image prefabPazzle;

    [SerializeField] private string tagDraggableName;

    [SerializeField] private Transform bufferDAD;

    private bool isOpen = false;

    private readonly List<RaycastResult> results = new(1);
    private PointerEventData pointerEventData;

    private Transform lastContainer;

    private Tween animationSelected;

    #endregion

    #region Enable/Disable IO

    public void EnableSelectIO()
    {
        ServiceLocator.Get<Keys>().ActionSelect.started -= ActionSelect;
        ServiceLocator.Get<Keys>().ActionSelect.started += ActionSelect;
    }
    public void DisableSelectIO()
    {
        ServiceLocator.Get<Keys>().ActionSelect.started -= ActionSelect;
    }
    public void EnableUnselectIO()
    {
        ServiceLocator.Get<Keys>().ActionUnselect.started -= ActionUnselect;
        ServiceLocator.Get<Keys>().ActionUnselect.started += ActionUnselect;
    }
    public void DisableUnselectIO()
    {
        ServiceLocator.Get<Keys>().ActionUnselect.started -= ActionUnselect;
    }
    public void EnableCancelIO()
    {
        ServiceLocator.Get<Keys>().ActionCancel.started -= ActionCancel;
        ServiceLocator.Get<Keys>().ActionCancel.started += ActionCancel;
    }
    public void DisableCancelIO()
    {
        ServiceLocator.Get<Keys>().ActionCancel.started -= ActionCancel;
    } 

    #endregion

    #region Initialize/Dispose

    public void Initialize()
    {
        pointerEventData = new PointerEventData(EventSystem.current);

        targetCanvasGroup.alpha = 0;

        DisableSelectIO();
        DisableUnselectIO();
        DisableCancelIO();

        ServiceLocator.Get<Keys>().TogglePoolPazzle.started += ActionOpen;

        Game.CallbackEnterPlay += CallbackEnterPlay;
        Game.CallbackExitPlay += CallbackExitPlay;
        Game.CallbackEnterNoPlay += CallbackEnterNoPlay;
    }

    public void Dispose()
    {
        ServiceLocator.Get<Keys>().TogglePoolPazzle.started -= ActionOpen;

        Game.CallbackEnterPlay -= CallbackEnterPlay;
        Game.CallbackExitPlay -= CallbackExitPlay;
        Game.CallbackEnterNoPlay -= CallbackEnterNoPlay;
    } 

    #endregion

    #region Callbacks

    private void CallbackEnterPlay()
    {
        ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();
    }
    private void CallbackExitPlay()
    {
        ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();
    }
    private void CallbackEnterNoPlay()
    {
        ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();
    } 

    #endregion

    #region SaveData

    public void CreateDefaultGameData(SaveManager.GameData gameData)
    {
        System.Random random = new();
        var list = Enumerable.Range(0, ServiceLocator.Get<GameStorage>().ListEndObjectsPoints.Count).OrderBy(x => random.Next());

        SaveManager.GameData.PazzleInfoInPool[] temp = new SaveManager.GameData.PazzleInfoInPool[list.Count()];

        int i = 0;
        foreach (var s in list)
        {
            temp[i] = new()
            {
                number = ServiceLocator.Get<GameStorage>().ListEndObjectsPoints[s].name
            };

            i++;
        }

        gameData.listPazzlesInPool = temp;
    }

    public void SaveGameData(SaveManager.GameData gameData)
    {
        SaveManager.GameData.PazzleInfoInPool[] temp = new SaveManager.GameData.PazzleInfoInPool[storagePazzle.childCount];

        int i = 0;
        foreach (Transform s in storagePazzle)
        {
            temp[i] = new()
            {
                number = s.GetChild(0).name,
                side = SaveManager.GameData.ForwardSide.Up,
            };

            i++;
        }

        gameData.listPazzlesInPool = temp;
    }

    public void ApplyGameData(SaveManager.GameData gameData)
    {
        ServiceLocator.Get<GameStorage>().DicPairPazzle.Clear();

        foreach (Transform s in storagePazzle)
        {
            GameObject.Destroy(s.gameObject);
        }

        for (int i = 0; i < gameData.listPazzlesInPool.Length; i++)
        {
            RectTransform tempContainer = new GameObject().AddComponent<RectTransform>();
            tempContainer.transform.SetParent(storagePazzle);

            tempContainer.transform.localScale = Vector3.one;
            tempContainer.transform.localRotation = Quaternion.identity;
            tempContainer.transform.localPosition = Vector3.zero;

            var tempImage = GameObject.Instantiate<Image>(prefabPazzle, tempContainer.transform);

            tempImage.name = gameData.listPazzlesInPool[i].number;

            var spriteObject = ServiceLocator.Get<GameStorage>().ListEndObjectsPoints.First(u => u.name == gameData.listPazzlesInPool[i].number);

            tempImage.sprite = spriteObject.sprite;

            tempImage.SetNativeSize();

            ServiceLocator.Get<GameStorage>().DicPairPazzle.Add(tempImage.transform, new()
            {
                EndPosition = spriteObject,
                IsEnd = false,
            });
        }

        targetLayoutGroup.CalculateLayoutInputHorizontal();
        targetLayoutGroup.CalculateLayoutInputVertical();
    } 

    #endregion

    private void ActionOpen(InputAction.CallbackContext context)
    {
        Debug.Log("ActionOpen_PoolPazzle");

        if (isOpen)
        {
            Close(u => u.targetCanvasGroup.DOFade(0, durationOpen).From(1), u =>
            {
                u.DisableSelectIO();
                u.DisableUnselectIO();
                u.DisableCancelIO();

                ServiceLocator.Get<PazzleBoard>().EnableSelectIO();
                ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();
                ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
                ServiceLocator.Get<PazzleBoard>().DisableCancelIO();
            });
        }
        else
        {
            Open(u => u.targetCanvasGroup.DOFade(1, durationOpen).From(0), u => 
            {
                ServiceLocator.Get<PazzleBoard>().DisableSelectIO();
                ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();
                ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
                ServiceLocator.Get<PazzleBoard>().DisableCancelIO();

                u.EnableSelectIO();
                u.DisableUnselectIO();
                u.DisableCancelIO();
            });
        }
    }

    private void ActionSelect(InputAction.CallbackContext context)
    {
        Debug.Log("ActionSelect_PoolPazzle");

        pointerEventData.position = Mouse.current.position.ReadValue();

        results.Clear();

        targetCanvasRaycaster.Raycast(pointerEventData, results);

        if (results.Any() && results.First().gameObject.CompareTag(tagDraggableName))
        {
            var tempObject = results.First().gameObject.transform;

            ServiceLocator.Get<DragAndDrop>().ActionSelect(tempObject, this, ServiceLocator.Get<PazzleBoard>());

            tempObject.SetParent(bufferDAD);

            Close(u => u.targetCanvasGroup.DOFade(0, durationOpen).From(1), u =>
            {
                ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();
                u.DisableSelectIO();
                u.EnableUnselectIO();
                u.EnableCancelIO();
            });

            if (tempObject.TryGetComponent<Outline>(out var outline))
            {
                animationSelected = outline
                    .DOColor(Color.blue, durationAnimSelected)
                    .From(Color.yellow)
                    .SetLoops(-1, LoopType.Yoyo)
                    .Play();
            }
        }
    }

    private void ActionUnselect(InputAction.CallbackContext context)
    {
        //Debug.Log(dadSystem.InputActionSelect.phase);
        
        //if (dadSystem.InputActionSelect.phase != InputActionPhase.Waiting)
        //{
        //    return;
        //}


        Debug.Log("ActionUnselect_PoolPazzle");

        if (ServiceLocator.Get<DragAndDrop>().ActionUnselect())
        {
            animationSelected?.Kill();

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();
            DisableCancelIO();
            DisableSelectIO();
            DisableUnselectIO();

            ServiceLocator.Get<PazzleBoard>().EnableSelectIO();
            ServiceLocator.Get<PazzleBoard>().DisableCancelIO();
            ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
            ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();

            GameObject.Destroy(lastContainer.gameObject);

            targetLayoutGroup.CalculateLayoutInputHorizontal();
            targetLayoutGroup.CalculateLayoutInputVertical();

            ServiceLocator.Get<DragAndDrop>().StopDAD();
        }
        else
        {
            animationSelected?.Kill();

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();
            DisableCancelIO();
            DisableSelectIO();
            DisableUnselectIO();

            ServiceLocator.Get<PazzleBoard>().EnableSelectIO();
            ServiceLocator.Get<PazzleBoard>().DisableCancelIO();
            ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
            ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();

            ServiceLocator.Get<DragAndDrop>().ActionCancel();
        }
    }

    private void ActionCancel(InputAction.CallbackContext context)
    {
        Debug.Log("ActionCancel_PoolPazzle");

        animationSelected?.Kill();

        ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();
        DisableCancelIO();
        DisableSelectIO();
        DisableUnselectIO();

        ServiceLocator.Get<PazzleBoard>().EnableSelectIO();
        ServiceLocator.Get<PazzleBoard>().DisableCancelIO();
        ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
        ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();

        ServiceLocator.Get<DragAndDrop>().ActionCancel();
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    public void Open(Func<PoolPazzle, Tween> animationOpen = default, Action<PoolPazzle> actionOpen = default)
    {
        if (!isOpen)
        {
            if (animationOpen != null)
            {
                animationOpen(this).Play();
            }
            else
            {
                targetCanvasGroup.alpha = 1;
            }

            actionOpen?.Invoke(this);

            //EnableSelectIO();
            //DisableUnselectIO();
            //DisableCancelIO();

            isOpen = true;
        }
    }

    public void Close(Func<PoolPazzle, Tween> animationClose = default, Action<PoolPazzle> actionClose = default)
    {
        if (isOpen)
        {
            if (animationClose != null)
            {
                animationClose(this).Play();
            }
            else
            {
                targetCanvasGroup.alpha = 0;
            }

            actionClose?.Invoke(this);

            //DisableSelectIO();
            //DisableUnselectIO();
            //DisableCancelIO();

            isOpen = false;
        }
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    public Plane GetPlane(Camera tempCamera)
    {
        Plane plane = new(
            (targetCanvasGroup.transform.position - tempCamera.transform.position).normalized,
            targetCanvasGroup.transform.position);

        return plane;
    }

    public void SavePoint(Transform draggableObject)
    {
        lastContainer = draggableObject.parent;
    }

    public void Return(Transform draggableObject)
    {
        var tempGameObject = GameObject.Instantiate(draggableObject, draggableObject.parent);

        DOTween.Sequence()
            .Append(tempGameObject.DOScale(Vector3.zero, durationAnimSelected))
            .Join(tempGameObject.DORotate(ServiceLocator.Get<GlobalStorage>().MainCamera.transform.forward + new Vector3(0, 0, 360), durationAnimSelected, RotateMode.WorldAxisAdd))
            .OnComplete(() => GameObject.Destroy(tempGameObject.gameObject))
            .Play();

        draggableObject.SetParent(lastContainer);

        draggableObject.localPosition = Vector3.zero;

        if (draggableObject.TryGetComponent<Outline>(out var outline))
        {
            outline.effectColor = Color.black;
        }
    }

    public bool TryAddObjectInSpace(Transform obj, Vector3 hitPoint, Camera tempCamera)
    {
        return true;
    }

    public void AddObjectInSpace(Transform draggableObject, Vector3 hitPoint)
    {
        RectTransform tempContainer = new GameObject().AddComponent<RectTransform>();
        tempContainer.transform.SetParent(storagePazzle);

        tempContainer.transform.localScale = Vector3.one;
        tempContainer.transform.localRotation = Quaternion.identity;
        tempContainer.transform.localPosition = Vector3.zero;

        draggableObject.SetParent(tempContainer);

        draggableObject.localPosition = Vector3.zero;

        if (draggableObject.TryGetComponent<Outline>(out var outline))
        {
            outline.effectColor = Color.black;
        }

        targetLayoutGroup.CalculateLayoutInputHorizontal();
        targetLayoutGroup.CalculateLayoutInputVertical();
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////
}
