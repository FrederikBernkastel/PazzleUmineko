using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class LoadingScreen : MonoBehaviour, IProgress<float>, IService
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private CanvasGroup canvasGroupDop;

    [SerializeField] private LoopType loopType;
    [SerializeField] private Ease ease;

    [SerializeField] private AnimInfo gear1;
    [SerializeField] private AnimInfo gear2;
    [SerializeField] private AnimInfo gear3;

    public void Initialize()
    {
        CreateLoadingScreenFSM().Register(Consts.LOADING_SCREEN_FSM).Initialize();

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).Start();
    }

    public void Dispose()
    {
        ServiceLocator.Unregister<FSM>(Consts.LOADING_SCREEN_FSM).Dispose();
    }

    public void Report(float value)
    {
        Debug.Log(value);
    }
}

public partial class LoadingScreen
{
    [Serializable]
    public struct AnimInfo
    {
        public RawImage gear;
        public Vector3 vector;
        public float durationAnimRotation;
    }

    private class Hide : FsmState
    {
        public CanvasGroup CanvasGroup1 { get; set; }
        public CanvasGroup CanvasGroup2 { get; set; }

        public Hide(FSM fsm) : base(fsm) { }

        private protected override void Enter()
        {
            CanvasGroup1.alpha = 0;
            CanvasGroup2.alpha = 0;

            CanvasGroup1.gameObject.SetActive(false);
            CanvasGroup2.gameObject.SetActive(false);
        }

        private protected override void Exit()
        {
            
        }
    }

    private class Show : FsmState
    {
        public CanvasGroup CanvasGroup1 { get; set; }
        public CanvasGroup CanvasGroup2 { get; set; }

        public AnimInfo Gear1 { get; set; }
        public AnimInfo Gear2 { get; set; }
        public AnimInfo Gear3 { get; set; }

        public LoopType LoopType { get; set; }
        public Ease Ease { get; set; }

        private Tween tween1, tween2, tween3;

        public Show(FSM fsm) : base(fsm) { }

        private protected override void Initialize()
        {
            tween1 = (Gear1.gear.transform as RectTransform)
                .DORotate(Gear1.vector, Gear1.durationAnimRotation)
                .SetLoops(-1, LoopType)
                .SetEase(Ease)
                .SetAutoKill(false);
            tween2 = (Gear2.gear.transform as RectTransform)
                .DORotate(Gear1.vector, Gear1.durationAnimRotation)
                .SetLoops(-1, LoopType)
                .SetEase(Ease)
                .SetAutoKill(false);
            tween3 = (Gear3.gear.transform as RectTransform)
                .DORotate(Gear1.vector, Gear1.durationAnimRotation)
                .SetLoops(-1, LoopType)
                .SetEase(Ease)
                .SetAutoKill(false);
        }

        private protected override void Dispose()
        {
            tween1.Kill();
            tween2.Kill();
            tween3.Kill();
        }

        private protected override void Enter()
        {
            CanvasGroup1.alpha = 1;
            CanvasGroup2.alpha = 1;

            CanvasGroup1.gameObject.SetActive(true);
            CanvasGroup2.gameObject.SetActive(true);

            tween1.Restart();
            tween2.Restart();
            tween3.Restart();
        }

        private protected override void Exit()
        {
            tween1.Pause();
            tween2.Pause();
            tween3.Pause();
        }
    }

    private FSM CreateLoadingScreenFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Hide = new Hide(fsm)
        {
            CanvasGroup1 = canvasGroup,
            CanvasGroup2 = canvasGroupDop,
        };

        FsmState state_Show = new Show(fsm)
        {
            CanvasGroup1 = canvasGroup,
            CanvasGroup2 = canvasGroupDop,

            Gear1 = gear1,
            Gear2 = gear2,
            Gear3 = gear3,

            LoopType = loopType,
            Ease = ease,
        };

        ParameterTrigger trigger_Show = new("Show");
        ParameterTrigger trigger_Hide = new("Hide");

        Transition transition_Show = new(state_Hide, state_Show, new ConditionTrigger(trigger_Show));
        Transition transition_Hide = new(state_Show, state_Hide, new ConditionTrigger(trigger_Hide));

        fsm.AddParameter(
            trigger_Show, 
            trigger_Hide);
        fsm.AddState(
            state_Hide, 
            state_Show);
        fsm.AddTransition(
            transition_Hide, 
            transition_Show);

        fsm.Default = state_Hide;

        return fsm;
    }
}