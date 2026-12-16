using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class QuickMenu : MonoBehaviour, IService
{
    #region Fields

    [SerializeField] private CanvasGroup target;

    [SerializeField] private Button buttonContinue;
    [SerializeField] private Button buttonSettings;
    [SerializeField] private Button buttonExitToMenu; 

    #endregion

    #region Initialize/Dispose

    public void Initialize()
    {
        buttonContinue.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("Play"));
        buttonExitToMenu.onClick.AddListener(() => SwitchesScenes.QuickMenuGameToMenu().Forget());

        CreateQuickMenuFSM().Register(Consts.QUICK_MENU_FSM).Initialize();

        ServiceLocator.Get<FSM>(Consts.QUICK_MENU_FSM).Start();

        Game.CallbackEnterPlay += CallbackEnterPlay;
        Game.CallbackExitPlay += CallbackExitPlay;
        Game.CallbackEnterPause += CallbackEnterPause;
        Game.CallbackExitPause += CallbackExitPause;
        Game.CallbackEnterEnd += CallbackEnterEnd;
        Game.CallbackEnterNoPlay += CallbackEnterNoPlay;
    }

    public void Dispose()
    {
        ServiceLocator.Unregister<FSM>(Consts.QUICK_MENU_FSM).Dispose();

        Game.CallbackEnterPlay -= CallbackEnterPlay;
        Game.CallbackExitPlay -= CallbackExitPlay;
        Game.CallbackEnterPause -= CallbackEnterPause;
        Game.CallbackExitPause -= CallbackExitPause;
        Game.CallbackEnterEnd -= CallbackEnterEnd;
        Game.CallbackEnterNoPlay -= CallbackEnterNoPlay;
    } 

    #endregion

    #region Callbacks

    private void CallbackEnterPlay()
    {
        ServiceLocator.Get<Keys>().ToggleQuickMenu.Enable();

        ServiceLocator.Get<Keys>().ToggleQuickMenu.started += EnterPause_started;
    }
    private void CallbackExitPlay()
    {
        ServiceLocator.Get<Keys>().ToggleQuickMenu.started -= EnterPause_started;
    }
    private void CallbackEnterPause()
    {
        ServiceLocator.Get<FSM>(Consts.QUICK_MENU_FSM).SetTrigger("Show");

        ServiceLocator.Get<Keys>().ToggleQuickMenu.started += ExitPause_started;
    }
    private void CallbackExitPause()
    {
        ServiceLocator.Get<FSM>(Consts.QUICK_MENU_FSM).SetTrigger("Hide");

        ServiceLocator.Get<Keys>().ToggleQuickMenu.started -= ExitPause_started;
    }
    private void CallbackEnterEnd()
    {
        ServiceLocator.Get<Keys>().ToggleQuickMenu.Disable();
    }
    private void CallbackEnterNoPlay()
    {
        ServiceLocator.Get<Keys>().ToggleQuickMenu.Disable();
    }

    private void EnterPause_started(InputAction.CallbackContext obj) => ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("Pause");
    private void ExitPause_started(InputAction.CallbackContext obj) => ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("Play"); 

    #endregion
}

public partial class QuickMenu
{
    #region States

    public class Hide : FsmState
    {
        public CanvasGroup CanvasGroup { get; set; }

        public Hide(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            CanvasGroup.alpha = 0;
            CanvasGroup.gameObject.SetActive(false);
        }

        private protected override void Exit()
        {

        }
    }

    public class Show : FsmState
    {
        public CanvasGroup CanvasGroup { get; set; }

        public Show(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            CanvasGroup.alpha = 1;
            CanvasGroup.gameObject.SetActive(true);
        }

        private protected override void Exit()
        {

        }
    }

    public class ToShow : FsmState
    {
        public CanvasGroup CanvasGroup { get; set; }
        public float Duration { get; set; }
        public Ease EaseType { get; set; }

        private Tween tween;

        public ToShow(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            tween ??= DOTween.Sequence()
                .Join(CanvasGroup.DOFade(1, Duration).From(0).SetEase(EaseType))
                .OnComplete(() => fsm.SetTrigger("Show"))
                .SetAutoKill(false);

            tween.Restart();
        }

        private protected override void Exit()
        {
            if (!tween.IsComplete())
            {
                tween.Complete();
            }
        }
    }

    public class ToHide : FsmState
    {
        public CanvasGroup CanvasGroup { get; set; }
        public float Duration { get; set; }
        public Ease EaseType { get; set; }

        private Tween tween;

        public ToHide(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            tween ??= DOTween.Sequence()
                .Join(CanvasGroup.DOFade(0, Duration).From(1).SetEase(EaseType))
                .OnComplete(() => fsm.SetTrigger("Hide"))
                .SetAutoKill(false);

            tween.Restart();
        }

        private protected override void Exit()
        {
            if (!tween.IsComplete())
            {
                tween.Complete();
            }
        }
    } 

    #endregion

    private FSM CreateQuickMenuFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Hide = new QuickMenu.Hide(fsm)
        {
            CanvasGroup = target,
        }.AddToFSM(fsm);

        FsmState state_Show = new QuickMenu.Show(fsm)
        {
            CanvasGroup = target,
        }.AddToFSM(fsm);

        Parameter trigger_Show = new ParameterTrigger("Show").AddToFSM(fsm);
        Parameter trigger_Hide = new ParameterTrigger("Hide").AddToFSM(fsm);

        Transition transition_Show = new Transition(state_Hide, state_Show, new ConditionTrigger(trigger_Show)).AddToFSM(fsm);
        Transition transition_Hide = new Transition(state_Show, state_Hide, new ConditionTrigger(trigger_Hide)).AddToFSM(fsm);

        fsm.Default = state_Hide;

        return fsm;
    }
}