using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public partial class MenuPage : MonoBehaviour, IService
{
    [Header("General")]
    [SerializeField] private CanvasGroup targetMenuPage;

    [Header("Buttons")]
    [SerializeField] private Button continueGame;
    [SerializeField] private Button startGame;
    [SerializeField] private Button settings;
    [SerializeField] private Button gameInfo;
    [SerializeField] private Button exitGame;

    public void Initialize()
    {
        continueGame.onClick.AddListener(() => SwitchesScenes.MenuToContinueGame().Forget());
        startGame.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("SelectionLevelPage"));
        settings.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("SettingsPage"));
        gameInfo.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("GameInfoPage"));
        exitGame.onClick.AddListener(() => Helper.ExitApplication());
    }

    public void Dispose()
    {

    }
}

public partial class MenuPage
{
    public class StateMenuPage : FsmState
    {
        public CanvasGroup Target { get; set; }
        public GameObject ContinueGame { get; set; }

        public StateMenuPage(FSM fsm) : base(fsm) { }

        private protected override void Enter()
        {
            Target.alpha = 1;

            Target.gameObject.SetActive(true);

            if (FileManager.IsExistFile(SaveManager.PathSaveGameFile, SaveManager.NameSaveGameFile, SaveManager.FormatSaveGameFile))
            {
                ContinueGame.SetActive(true);
            }
            else
            {
                ContinueGame.SetActive(false);
            }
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

    public FsmState CreateStateMenuPage(FSM fsm)
    {
        return new StateMenuPage(fsm)
        {
            Target = targetMenuPage,
            ContinueGame = continueGame.transform.parent.gameObject,
        };
    }
}