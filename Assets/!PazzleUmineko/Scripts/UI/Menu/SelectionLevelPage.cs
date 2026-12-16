using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public partial class SelectionLevelPage : MonoBehaviour, IService
{
    [Header("General")]
    [SerializeField] private CanvasGroup targetSettingsPage;
    [SerializeField] private Transform storageLevel;

    [Header("Buttons")]
    [SerializeField] private Button buttonBack;

    [Header("Prefabs")]
    [SerializeField] private Button prefabLevel;

    public void Initialize()
    {
        buttonBack.onClick.AddListener(() => ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage"));

        foreach (Transform s in storageLevel)
        {
            GameObject.Destroy(s.gameObject);
        }

        foreach (var s in ServiceLocator.Get<GlobalStorage>().Levels)
        {
            var icon = GameObject.Instantiate(prefabLevel, storageLevel);

            icon.GetComponent<Image>().sprite = Helper.TextureToSprite(s.endImage);

            icon.onClick.AddListener(() =>
            {
                SwitchesScenes.MenuToGame(s).Forget();
            });
        }
    }

    public void Dispose()
    {

    }
}

public partial class SelectionLevelPage
{
    public class StateSelectionLevelPage : FsmState
    {
        public CanvasGroup Target { get; set; }

        public StateSelectionLevelPage(FSM fsm) : base(fsm) { }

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

    public FsmState CreateStateSelectionLevelPage(FSM fsm)
    {
        return new StateSelectionLevelPage(fsm)
        {
            Target = targetSettingsPage,
        };
    }
}