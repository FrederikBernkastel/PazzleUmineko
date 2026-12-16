using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class DragAndDrop : MonoBehaviour, IService
{
    [SerializeField] private float mouseDragSpeed = .1f;

    private Coroutine currentCoroutine;
    private ISpace<Transform> lastSpace;
    private ISpace<Transform> newSpace;
    private Vector3 lastPosition;
    public Transform CurrentDraggableObject { get; private set; }

    private FSM pazzleFragment;

    public void Initialize()
    {
        pazzleFragment = CreatePazzleFragmentFSM();

        pazzleFragment.Initialize();

        Game.CallbackEnterPlay += CallbackEnterPlay;
        Game.CallbackExitPlay += CallbackExitPlay;
        Game.CallbackEnterNoPlay += CallbackEnterNoPlay;
    }

    public void Dispose()
    {
        pazzleFragment.Dispose();

        Game.CallbackEnterPlay -= CallbackEnterPlay;
        Game.CallbackExitPlay -= CallbackExitPlay;
        Game.CallbackEnterNoPlay -= CallbackEnterNoPlay;
    }

    private void CallbackEnterPlay()
    {
        ServiceLocator.Get<Keys>().ActionTip.Enable();
        ServiceLocator.Get<Keys>().ActionCancel.Enable();
        ServiceLocator.Get<Keys>().ActionReturnToPool.Enable();
        ServiceLocator.Get<Keys>().ActionUnselect.Enable();
        ServiceLocator.Get<Keys>().ActionSelect.Enable();
    }
    private void CallbackExitPlay()
    {
        ServiceLocator.Get<Keys>().ActionTip.Disable();
        ServiceLocator.Get<Keys>().ActionCancel.Disable();
        ServiceLocator.Get<Keys>().ActionReturnToPool.Disable();
        ServiceLocator.Get<Keys>().ActionUnselect.Disable();
        ServiceLocator.Get<Keys>().ActionSelect.Disable();

        StopDAD();
    }
    private void CallbackEnterNoPlay()
    {
        ServiceLocator.Get<Keys>().ActionTip.Disable();
        ServiceLocator.Get<Keys>().ActionCancel.Disable();
        ServiceLocator.Get<Keys>().ActionReturnToPool.Disable();
        ServiceLocator.Get<Keys>().ActionUnselect.Disable();
        ServiceLocator.Get<Keys>().ActionSelect.Disable();
    }

    public void ActionSelect(
        Transform draggableObject,
        ISpace<Transform> lastSpace,
        ISpace<Transform> newSpace)
    {
        if (CurrentDraggableObject == null)
        {
            this.lastSpace = lastSpace;
            this.newSpace = newSpace;

            CurrentDraggableObject = draggableObject;

            this.lastSpace.SavePoint(draggableObject);

            currentCoroutine = StartCoroutine(DragUpdate(this.newSpace.GetPlane(ServiceLocator.Get<GlobalStorage>().MainCamera), draggableObject));
        }
    }

    private void MousePressed(InputAction.CallbackContext context)
    {
        pazzleFragment.SetTrigger("ToShow");
    }

    private IEnumerator DragUpdate(Plane centerPlane, Transform draggableObject)
    {
        ServiceLocator.Get<Keys>().ActionTip.started += MousePressed;
        CurrentDraggableObject = draggableObject;
        Vector3 velocity = Vector3.zero;

        pazzleFragment.Start();

        while (true)
        {
            Ray ray = ServiceLocator.Get<GlobalStorage>().MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (centerPlane.Raycast(ray, out var distance))
            {
                lastPosition = ray.GetPoint(distance);

                draggableObject.position = Vector3.SmoothDamp(draggableObject.position,
                    lastPosition, ref velocity, mouseDragSpeed);
            }

            yield return null;
        }
    }

    public bool ActionUnselect()
    {
        if (CurrentDraggableObject != null)
        {
            if (newSpace.TryAddObjectInSpace(CurrentDraggableObject, lastPosition, ServiceLocator.Get<GlobalStorage>().MainCamera))
            {
                newSpace.AddObjectInSpace(CurrentDraggableObject, lastPosition);

                return true;
            }
        }

        return false;
    }

    public void ActionCancel()
    {
        if (CurrentDraggableObject != null)
        {
            lastSpace.Return(CurrentDraggableObject);

            StopDAD();
        }
    }

    public void StopDAD()
    {
        if (CurrentDraggableObject != null)
        {
            StopCoroutine(currentCoroutine);
            ServiceLocator.Get<Keys>().ActionTip.started -= MousePressed;

            pazzleFragment.SetTrigger("ToHide");

            currentCoroutine = null;
            CurrentDraggableObject = null;
            lastSpace = null;
            newSpace = null;
        }
    }

    public Transform ActionReturnToPool(ISpace<Transform> newSpace)
    {
        if (newSpace.TryAddObjectInSpace(CurrentDraggableObject, lastPosition, ServiceLocator.Get<GlobalStorage>().MainCamera))
        {
            var tempGameObject = GameObject.Instantiate(CurrentDraggableObject, CurrentDraggableObject.parent);

            newSpace.AddObjectInSpace(CurrentDraggableObject, lastPosition);

            StopDAD();

            return tempGameObject;
        }

        return null;
    }
}

public partial class DragAndDrop
{
    public class Hide : FsmState
    {
        public Hide(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            if (ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject != null)
            {
                ServiceLocator.Get<GameStorage>()
                .DicPairPazzle[ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject]
                .EndPosition.color = new();
            }
        }

        private protected override void Exit()
        {

        }
    }

    public class Show : FsmState
    {
        public float DurationPause { get; set; }

        private Tween tempTween;

        public Show(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            tempTween = DOTween.Sequence().AppendInterval(DurationPause).OnComplete(() => fsm.SetTrigger("ToHide")).Play();

            tempTween.Play();
        }

        private protected override void Exit()
        {
            tempTween.Kill();
        }
    }

    public class ToShow : FsmState
    {
        public static Tween tempTweenStatic;

        public Color ColorSource { get; set; }
        public Color ColorTarget { get; set; }
        public float DurationAnim { get; set; }

        public float DurationFade { get; set; }

        private Tween tempTween;

        [RuntimeInitializeOnLoadMethod]
        static void Init()
        {
            tempTweenStatic = null;
        }

        public ToShow(FSM fsm) : base(fsm)
        {

        }

        private protected override void Enter()
        {
            Debug.Log("ToShow_PazzleFragment");

            ServiceLocator.Get<GameStorage>()
                .DicPairPazzle[ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject].EndPosition.color = ColorSource;

            tempTween = ServiceLocator.Get<GameStorage>()
                .DicPairPazzle[ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject]
                .EndPosition.DOFade(1, DurationFade).From(0).OnComplete(() => fsm.SetTrigger("Show"));

            tempTweenStatic = ServiceLocator.Get<GameStorage>()
                .DicPairPazzle[ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject]
                .EndPosition.DOBlendableColor(ColorTarget, DurationAnim).From(true).SetLoops(-1, LoopType.Yoyo);

            tempTween.Play();
            tempTweenStatic.Play();
        }

        private protected override void Exit()
        {
            tempTween.Kill();
        }
    }

    public class ToHide : FsmState
    {
        public float DurationFade { get; set; }

        private Tween tempTween;

        public ToHide(FSM fsm) : base(fsm)
        {

        }

        private protected override void Enter()
        {
            tempTween = ServiceLocator.Get<GameStorage>()
                .DicPairPazzle[ServiceLocator.Get<DragAndDrop>().CurrentDraggableObject]
                .EndPosition.DOFade(0, DurationFade).OnComplete(() => fsm.SetTrigger("Hide"));

            tempTween.Play();
        }

        private protected override void Exit()
        {
            tempTween.Kill();
            ToShow.tempTweenStatic.Kill();
        }
    }

    private FSM CreatePazzleFragmentFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Hide = new DragAndDrop.Hide(fsm)
        {

        }.AddToFSM(fsm);

        FsmState state_Show = new DragAndDrop.Show(fsm)
        {
            DurationPause = 3,
        }.AddToFSM(fsm);

        FsmState state_ToShow = new DragAndDrop.ToShow(fsm)
        {
            ColorSource = Color.red,
            ColorTarget = Color.yellow,
            DurationAnim = 1,
            DurationFade = 1,
        }.AddToFSM(fsm);

        FsmState state_ToHide = new DragAndDrop.ToHide(fsm)
        {
            DurationFade = 1,
        }.AddToFSM(fsm);

        Parameter trigger_Show = new ParameterTrigger("Show").AddToFSM(fsm);
        Parameter trigger_Hide = new ParameterTrigger("Hide").AddToFSM(fsm);
        Parameter trigger_ToShow = new ParameterTrigger("ToShow").AddToFSM(fsm);
        Parameter trigger_ToHide = new ParameterTrigger("ToHide").AddToFSM(fsm);

        Transition transition_ToShow = new Transition(state_Hide, state_ToShow, new ConditionTrigger(trigger_ToShow)).AddToFSM(fsm);
        Transition transition_Show = new Transition(state_ToShow, state_Show, new ConditionTrigger(trigger_Show)).AddToFSM(fsm);
        Transition transition_ToHide = new Transition(state_Show, state_ToHide, new ConditionTrigger(trigger_ToHide)).AddToFSM(fsm);
        Transition transition_ToHide_Dop = new Transition(state_ToShow, state_ToHide, new ConditionTrigger(trigger_ToHide)).AddToFSM(fsm);
        Transition transition_Hide = new Transition(state_ToHide, state_Hide, new ConditionTrigger(trigger_Hide)).AddToFSM(fsm);

        fsm.Default = state_Hide;

        return fsm;
    }
}