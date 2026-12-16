using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public interface ISpace<T> where T: class
{
    public void Return(T obj);
    public bool TryAddObjectInSpace(T obj, Vector3 hitPoint, Camera tempCamera);
    public void SavePoint(Transform draggableObject);
    public Plane GetPlane(Camera tempCamera);
    public void AddObjectInSpace(T obj, Vector3 hitPoint);
}

public class PazzleBoard : MonoBehaviour, ISpace<Transform>, IService, ISaveObject
{
    [SerializeField] private GraphicRaycaster raycaster;

    [SerializeField] private string tagDraggableName;
    [SerializeField] private string tagUndraggableName;

    [SerializeField] private Transform storageFinishPazzle;
    [SerializeField] private Transform storageUnfinishPazzle;

    [SerializeField] private float relat = 1f;
    [SerializeField] private float durationAnimSelected = 1f;

    [SerializeField] private LayerMask layerMask;

    [SerializeField] private Transform bufferDAD;

    private readonly List<RaycastResult> results = new(1);
    private PointerEventData pointerEventData;
    private Tween animationSelected;
    private Vector3 lastPositionDraggableObject;
    private Transform lastContainer;

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    public void Initialize()
    {
        pointerEventData = new PointerEventData(EventSystem.current);

        EnableSelectIO();
        DisableUnselectIO();
        DisableReturnToPoolIO();
        DisableCancelIO();
    }

    public void Dispose()
    {

    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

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

    public void EnableReturnToPoolIO()
    {
        ServiceLocator.Get<Keys>().ActionReturnToPool.started -= ActionReturnToPool;
        ServiceLocator.Get<Keys>().ActionReturnToPool.started += ActionReturnToPool;
    }

    public void DisableReturnToPoolIO()
    {
        ServiceLocator.Get<Keys>().ActionReturnToPool.started -= ActionReturnToPool;
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    private void ActionSelect(InputAction.CallbackContext context)
    {
        pointerEventData.position = Mouse.current.position.ReadValue();

        results.Clear();

        raycaster.Raycast(pointerEventData, results);

        if (results.Any() && results.First().gameObject.CompareTag(tagDraggableName))
        {
            var tempObject = results.First().gameObject.transform;

            ServiceLocator.Get<DragAndDrop>().ActionSelect(tempObject, this, this);

            tempObject.SetParent(bufferDAD);

            DisableSelectIO();
            EnableReturnToPoolIO();
            EnableUnselectIO();
            EnableCancelIO();

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();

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
        if (ServiceLocator.Get<DragAndDrop>().ActionUnselect())
        {
            animationSelected?.Kill();

            EnableSelectIO();
            DisableCancelIO();
            DisableUnselectIO();
            DisableReturnToPoolIO();

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();

            ServiceLocator.Get<DragAndDrop>().StopDAD();
        }
        else
        {
            animationSelected?.Kill();

            EnableSelectIO();
            DisableCancelIO();
            DisableUnselectIO();
            DisableReturnToPoolIO();

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Enable();

            ServiceLocator.Get<DragAndDrop>().ActionCancel();
        }
    }

    private void ActionCancel(InputAction.CallbackContext context)
    {
        animationSelected?.Kill();

        EnableSelectIO();
        DisableCancelIO();
        DisableUnselectIO();
        DisableReturnToPoolIO();

        ServiceLocator.Get<DragAndDrop>().ActionCancel();
    }

    private void ActionReturnToPool(InputAction.CallbackContext context)
    {
        var tempGameObject = ServiceLocator.Get<DragAndDrop>().ActionReturnToPool(ServiceLocator.Get<PoolPazzle>());

        if (tempGameObject == null)
        {
            return;
        }

        DOTween.Sequence()
            .Append(tempGameObject.DOScale(Vector3.zero, durationAnimSelected))
            .Join(tempGameObject.DORotate(ServiceLocator.Get<GlobalStorage>().MainCamera.transform.forward + new Vector3(0, 0, 360), durationAnimSelected, RotateMode.WorldAxisAdd))
            .OnComplete(() => GameObject.Destroy(tempGameObject.gameObject))
            .Play();
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    public Plane GetPlane(Camera tempCamera)
    {
        Plane plane = new(
            (raycaster.transform.position - tempCamera.transform.position).normalized,
            raycaster.transform.position);

        return plane;
    }

    public void Return(Transform draggableObject)
    {
        draggableObject.DOMove(lastPositionDraggableObject, durationAnimSelected).Play();


        //draggableObject.position = lastPositionDraggableObject;
        draggableObject.SetParent(lastContainer);

        if (draggableObject.TryGetComponent<Outline>(out var outline))
        {
            outline.effectColor = Color.black;
        }
    }

    public void SavePoint(Transform draggableObject)
    {
        lastPositionDraggableObject = draggableObject.position;
        lastContainer = storageUnfinishPazzle;
    }

    public void AddObjectInSpace(Transform draggableObject, Vector3 hitPoint)
    {
        bool isEnd = false;

        if (Mathf.Abs(hitPoint.x - ServiceLocator.Get<GameStorage>().DicPairPazzle[draggableObject].EndPosition.transform.position.x) <= relat &&
            Mathf.Abs(hitPoint.y - ServiceLocator.Get<GameStorage>().DicPairPazzle[draggableObject].EndPosition.transform.position.y) <= relat)
        {
            hitPoint = ServiceLocator.Get<GameStorage>().DicPairPazzle[draggableObject].EndPosition.transform.position;

            isEnd = true;
        }
        else
        {
            hitPoint = new Vector3(hitPoint.x, hitPoint.y, 0);
        }

        draggableObject.DOMove(hitPoint, durationAnimSelected).Play();

        //draggableObject.position = hitPoint;

        if (isEnd)
        {
            draggableObject.tag = tagUndraggableName;

            draggableObject.SetParent(storageFinishPazzle);

            if (draggableObject.TryGetComponent<Outline>(out var outline))
            {
                outline.DOFade(0, durationAnimSelected).From(1).Play();
            }

            ServiceLocator.Get<GameStorage>().DicPairPazzle[draggableObject].IsEnd = true;

            bool isEndGame = true;

            foreach (var s in ServiceLocator.Get<GameStorage>().DicPairPazzle)
            {
                if (!s.Value.IsEnd)
                {
                    isEndGame = false;
                }
            }

            if (isEndGame)
            {
                Game.ActionEnd();
            }
        }
        else
        {
            draggableObject.SetParent(storageUnfinishPazzle);

            if (draggableObject.TryGetComponent<Outline>(out var outline))
            {
                outline.effectColor = Color.black;
            }
        }

        //transformPazzle.DOMove(positionEnd, duration).Play();
    }

    public bool TryAddObjectInSpace(Transform pazzle, Vector3 hitPoint, Camera tempCamera)
    {
        

        //pazzle.transform.DOMoveZ(storageUnfinishPazzle.transform.position.z, duration, true).Play();

        Ray ray = tempCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, float.MaxValue, layerMask))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////

    public void CreateDefaultGameData(SaveManager.GameData gameData)
    {
        SaveManager.GameData.PazzleInfoInBoard[] temp = Enumerable.Empty<SaveManager.GameData.PazzleInfoInBoard>().ToArray();

        gameData.listPazzlesInBoard = temp;
    }

    public void SaveGameData(SaveManager.GameData gameData)
    {
        SaveManager.GameData.PazzleInfoInBoard[] temp = 
            new SaveManager.GameData.PazzleInfoInBoard[storageFinishPazzle.childCount + storageUnfinishPazzle.childCount];

        int i = 0;

        foreach (Transform s in storageFinishPazzle)
        {
            temp[i] = new()
            {
                number = s.name,
                side = SaveManager.GameData.ForwardSide.Up,
                position = s.localPosition,
                rotation = s.localRotation,
                scale = s.localScale,
                isEnd = true,
            };

            i++;
        }

        foreach (Transform s in storageUnfinishPazzle)
        {
            temp[i] = new()
            {
                number = s.name,
                side = SaveManager.GameData.ForwardSide.Up,
                position = s.localPosition,
                rotation = s.localRotation,
                scale = s.localScale,
                isEnd = false,
            };

            i++;
        }

        gameData.listPazzlesInBoard = temp;
    }

    public void ApplyGameData(SaveManager.GameData gameData)
    {
        foreach (Transform s in bufferDAD)
        {
            GameObject.Destroy(s.gameObject);
        }

        foreach (Transform s in storageFinishPazzle)
        {
            GameObject.Destroy(s.gameObject);
        }

        foreach (Transform s in storageUnfinishPazzle)
        {
            GameObject.Destroy(s.gameObject);
        }

        for (int i = 0; i < gameData.listPazzlesInBoard.Length; i++)
        {
            if (!gameData.listPazzlesInBoard[i].isEnd)
            {
                var tempImage = GameObject.Instantiate<Image>(
                    ServiceLocator.Get<PoolPazzle>().prefabPazzle,
                    storageUnfinishPazzle);

                tempImage.name = gameData.listPazzlesInBoard[i].number;

                var spriteObject = ServiceLocator.Get<GameStorage>().ListEndObjectsPoints.First(u => u.name == gameData.listPazzlesInBoard[i].number);

                tempImage.sprite = spriteObject.sprite;

                tempImage.SetNativeSize();

                tempImage.transform.localPosition = gameData.listPazzlesInBoard[i].position;
                tempImage.transform.localRotation = gameData.listPazzlesInBoard[i].rotation;
                tempImage.transform.localScale = gameData.listPazzlesInBoard[i].scale;

                if (tempImage.TryGetComponent<Outline>(out var outline))
                {
                    outline.effectColor = Color.black;
                }

                ServiceLocator.Get<GameStorage>().DicPairPazzle.Add(tempImage.transform, new()
                {
                    EndPosition = spriteObject,
                    IsEnd = false,
                });
            }
            else
            {
                var tempImage = GameObject.Instantiate<Image>(
                    ServiceLocator.Get<PoolPazzle>().prefabPazzle,
                    storageFinishPazzle);

                tempImage.name = gameData.listPazzlesInBoard[i].number;

                var spriteObject = ServiceLocator.Get<GameStorage>().ListEndObjectsPoints.First(u => u.name == gameData.listPazzlesInBoard[i].number);

                tempImage.sprite = spriteObject.sprite;

                tempImage.SetNativeSize();

                tempImage.transform.localPosition = gameData.listPazzlesInBoard[i].position;
                tempImage.transform.localRotation = gameData.listPazzlesInBoard[i].rotation;
                tempImage.transform.localScale = gameData.listPazzlesInBoard[i].scale;

                tempImage.tag = tagUndraggableName;

                if (tempImage.TryGetComponent<Outline>(out var outline))
                {
                    outline.effectColor = new(outline.effectColor.r, outline.effectColor.g, outline.effectColor.b, 0);
                }

                ServiceLocator.Get<GameStorage>().DicPairPazzle.Add(tempImage.transform, new()
                {
                    EndPosition = spriteObject,
                    IsEnd = true,
                });
            }
        }
    }

    ////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////
}
