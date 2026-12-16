using UnityEngine;
using UnityEngine.UI;

public partial class GameInfoPage : MonoBehaviour, IService
{
    [Header("General")]
    [SerializeField] private CanvasGroup targetGameInfoPage;

    [Header("Buttons")]
    [SerializeField] private Button buttonBack;

    public void Initialize()
    {
        buttonBack.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage"));
    }

    public void Dispose()
    {

    }
}

public partial class GameInfoPage
{
    public class StateGameInfoPage : FsmState
    {
        public CanvasGroup Target { get; set; }

        public StateGameInfoPage(FSM fsm) : base(fsm) { }

        private protected override void Enter()
        {
            Target.alpha = 1;

            Target.gameObject.SetActive(true);
        }

        private protected override void Exit()
        {
            Target.alpha = 0;

            Target.gameObject.SetActive(false);
        }

        private protected override void Initialize()
        {
            Target.alpha = 0;

            Target.gameObject.SetActive(false);
        }
    }

    public FsmState CreateStateGameInfoPage(FSM fsm)
    {
        return new StateGameInfoPage(fsm)
        {
            Target = targetGameInfoPage,
        };
    }
}