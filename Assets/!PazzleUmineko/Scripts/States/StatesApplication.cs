using DG.Tweening;

public static class StatesApplication
{
    public class ToGeneralMenu : FsmState
    {
        public ToGeneralMenu(FSM fsm) : base(fsm)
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
    public class GeneralMenu : FsmState
    {
        public GeneralMenu(FSM fsm) : base(fsm)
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

    public class Game : FsmState
    {
        public float DurationPause { get; set; }

        private Tween tempTween;

        public Game(FSM fsm) : base(fsm)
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
}
