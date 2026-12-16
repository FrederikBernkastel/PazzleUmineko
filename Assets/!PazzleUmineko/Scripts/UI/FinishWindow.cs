using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public partial class FinishWindow : MonoBehaviour, IService
{
    [SerializeField] private CanvasGroup target;

    [SerializeField] private Button buttonExitToMenu;

    public void Initialize()
    {
        buttonExitToMenu.onClick.AddListener(() => SwitchesScenes.FinishGameToMenu().Forget());

        CreateFinishWindowFSM().Register(Consts.FINISH_WINDOW_FSM).Initialize();

        ServiceLocator.Get<FSM>(Consts.FINISH_WINDOW_FSM).Start();
    }

    public void Dispose()
    {
        ServiceLocator.Unregister<FSM>(Consts.FINISH_WINDOW_FSM).Dispose();
    }
}

public partial class FinishWindow
{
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

    private FSM CreateFinishWindowFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Hide = new FinishWindow.Hide(fsm)
        {
            CanvasGroup = target,
        }.AddToFSM(fsm);

        FsmState state_Show = new FinishWindow.Show(fsm)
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