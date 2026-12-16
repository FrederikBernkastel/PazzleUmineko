using UnityEngine;
using UnityEngine.UI;

public partial class Menu : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private GameObject targetBoard;
    [SerializeField] private RawImage backImage;

    public virtual void Initialize()
    {
        GetComponentInChildren<MenuPage>()?.Register().Initialize();
        GetComponentInChildren<SelectionLevelPage>()?.Register().Initialize();
        GetComponentInChildren<SettingsPage>()?.Register().Initialize();
        //GetComponentInChildren<GameInfoPage>()?.Register().Initialize();

        CreateBorderMenuFSM().Register(Consts.BORDER_MENU_FSM).Initialize();
        CreateMenuFSM().Register(Consts.MENU_FSM).Initialize();

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).Start();
        ServiceLocator.Get<FSM>(Consts.MENU_FSM).Start();

        backImage.texture = ServiceLocator.Get<GlobalStorage>().RT;
    }

    public virtual void Dispose()
    {
        GetComponentInChildren<MenuPage>()?.Unregister().Dispose();
        GetComponentInChildren<SelectionLevelPage>()?.Unregister().Dispose();
        GetComponentInChildren<SettingsPage>()?.Unregister().Dispose();
        //GetComponentInChildren<GameInfoPage>()?.Unregister().Dispose();

        ServiceLocator.Unregister<FSM>(Consts.BORDER_MENU_FSM).Dispose();
        ServiceLocator.Unregister<FSM>(Consts.MENU_FSM).Dispose();
    }
}

public partial class Menu
{
    public class Hide : FsmState
    {
        public GameObject Target { get; set; }

        public Hide(FSM fsm) : base(fsm) { }

        private protected override void Enter()
        {
            Target.SetActive(false);
        }

        private protected override void Exit()
        {

        }
    }

    public class Show : FsmState
    {
        public GameObject Target { get; set; }

        public Show(FSM fsm) : base(fsm) { }

        private protected override void Enter()
        {
            Target.SetActive(true);
        }

        private protected override void Exit()
        {

        }
    }

    private FSM CreateMenuFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_MenuPage = ServiceLocator.Get<MenuPage>().CreateStateMenuPage(fsm);
        FsmState state_SelectionLevelPage = ServiceLocator.Get<SelectionLevelPage>().CreateStateSelectionLevelPage(fsm);
        FsmState state_SettingsPage = ServiceLocator.Get<SettingsPage>().CreateStateSettingsPage(fsm);

        ParameterTrigger trigger_MenuPage = new("MenuPage");
        ParameterTrigger trigger_SelectionLevelPage = new("SelectionLevelPage");
        ParameterTrigger trigger_SettingsPage = new("SettingsPage");

        Transition transition_SelectionLevelPageToMenuPage = new(state_SelectionLevelPage, state_MenuPage, new ConditionTrigger(trigger_MenuPage));
        Transition transition_SettingsPageToMenuPage = new(state_SettingsPage, state_MenuPage, new ConditionTrigger(trigger_MenuPage));
        Transition transition_MenuPageToSelectionLevelPage = new(state_MenuPage, state_SelectionLevelPage, new ConditionTrigger(trigger_SelectionLevelPage));
        Transition transition_MenuPageToSettingsPage = new(state_MenuPage, state_SettingsPage, new ConditionTrigger(trigger_SettingsPage));

        fsm.AddParameter(
            trigger_MenuPage,
            trigger_SelectionLevelPage,
            trigger_SettingsPage);
        fsm.AddState(
            state_MenuPage,
            state_SelectionLevelPage,
            state_SettingsPage);
        fsm.AddTransition(
            transition_SelectionLevelPageToMenuPage,
            transition_SettingsPageToMenuPage,
            transition_MenuPageToSelectionLevelPage,
            transition_MenuPageToSettingsPage);

        fsm.Default = state_MenuPage;

        return fsm;
    }

    private FSM CreateBorderMenuFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Hide = new Menu.Hide(fsm)
        {
            Target = targetBoard,
        }.AddToFSM(fsm);

        FsmState state_Show = new Menu.Show(fsm)
        {
            Target = targetBoard,
        }.AddToFSM(fsm);

        Parameter trigger_Show = new ParameterTrigger("Show").AddToFSM(fsm);
        Parameter trigger_Hide = new ParameterTrigger("Hide").AddToFSM(fsm);

        Transition transition_Show = new Transition(state_Hide, state_Show, new ConditionTrigger(trigger_Show)).AddToFSM(fsm);
        Transition transition_Hide = new Transition(state_Show, state_Hide, new ConditionTrigger(trigger_Hide)).AddToFSM(fsm);

        fsm.Default = state_Hide;

        return fsm;
    }
}
