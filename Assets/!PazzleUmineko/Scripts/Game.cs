using System;
using UnityEngine;

public partial class Game : MonoBehaviour, IService
{
    public static void ActionEnd()
    {
        ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();
        ServiceLocator.Get<PoolPazzle>().DisableCancelIO();
        ServiceLocator.Get<PoolPazzle>().DisableSelectIO();
        ServiceLocator.Get<PoolPazzle>().DisableUnselectIO();

        ServiceLocator.Get<PazzleBoard>().DisableUnselectIO();
        ServiceLocator.Get<PazzleBoard>().DisableSelectIO();
        ServiceLocator.Get<PazzleBoard>().DisableReturnToPoolIO();
        ServiceLocator.Get<PazzleBoard>().DisableCancelIO();

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("End");
    }
    
    public void Initialize()
    {
        CreateGameFSM().Register(Consts.GAME_FSM).Initialize();

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).Start();
    }

    public void Dispose()
    {
        ServiceLocator.Unregister<FSM>(Consts.GAME_FSM).Dispose();
    }

    public static void SaveGameData(SaveManager.GameData gameData)
    {
        ServiceLocator.Get<PoolPazzle>().SaveGameData(gameData);
        ServiceLocator.Get<PazzleBoard>().SaveGameData(gameData);
    }

    public static void ApplyGameData(SaveManager.GameData gameData)
    {
        ServiceLocator.Get<PoolPazzle>().ApplyGameData(gameData);
        ServiceLocator.Get<PazzleBoard>().ApplyGameData(gameData);
    }

    public static void CreateDafaultGameData(SaveManager.GameData gameData)
    {
        ServiceLocator.Get<PoolPazzle>().CreateDefaultGameData(gameData);
        ServiceLocator.Get<PazzleBoard>().CreateDefaultGameData(gameData);
    }
}

public partial class Game
{
    public static Action CallbackEnterPlay { get; set; } = delegate { };
    public static Action CallbackExitPlay { get; set; } = delegate { };
    public static Action CallbackEnterPause { get; set; } = delegate { };
    public static Action CallbackExitPause { get; set; } = delegate { };
    public static Action CallbackEnterEnd { get; set; } = delegate { };
    public static Action CallbackExitEnd { get; set; } = delegate { };
    public static Action CallbackEnterNoPlay { get; set; } = delegate { };
    public static Action CallbackExitNoPlay { get; set; } = delegate { };

    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        CallbackEnterPlay = delegate { };
        CallbackExitPlay = delegate { };
        CallbackEnterPause = delegate { };
        CallbackExitPause = delegate { };
        CallbackEnterEnd = delegate { };
        CallbackExitEnd = delegate { };
        CallbackEnterNoPlay = delegate { };
        CallbackExitNoPlay = delegate { };
    }

    public class Play : FsmState
    {
        public Play(FSM fsm) : base(fsm)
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

            CallbackEnterPlay();
        }

        private protected override void Exit()
        {
            CallbackExitPlay();
        }
    }

    public class Pause : FsmState
    {
        public Pause(FSM fsm) : base(fsm)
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

            CallbackEnterPause();
        }

        private protected override void Exit()
        {
            CallbackExitPause();
        }
    }

    public class End : FsmState
    {
        public End(FSM fsm) : base(fsm)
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

            ServiceLocator.Get<Keys>().TogglePoolPazzle.Disable();
            ServiceLocator.Get<Keys>().ToggleTip.Disable();

            ServiceLocator.Get<FSM>(Consts.FINISH_WINDOW_FSM).SetTrigger("Show");

            CallbackEnterEnd();
        }

        private protected override void Exit()
        {
            ServiceLocator.Get<FSM>(Consts.FINISH_WINDOW_FSM).SetTrigger("Hide");

            CallbackExitEnd();
        }
    }

    public class NoPlay : FsmState
    {
        public NoPlay(FSM fsm) : base(fsm)
        {
        }

        private protected override void Enter()
        {
            CallbackEnterNoPlay();
        }

        private protected override void Exit()
        {
            CallbackExitNoPlay();
        }
    }

    private FSM CreateGameFSM()
    {
        FSM fsm = new(this.GetType());

        FsmState state_Play = new Game.Play(fsm).AddToFSM(fsm);
        FsmState state_Pause = new Game.Pause(fsm).AddToFSM(fsm);
        FsmState state_End = new Game.End(fsm).AddToFSM(fsm);
        FsmState state_NoPlay = new Game.NoPlay(fsm).AddToFSM(fsm);

        Parameter trigger_Pause = new ParameterTrigger("Pause").AddToFSM(fsm);
        Parameter trigger_Play = new ParameterTrigger("Play").AddToFSM(fsm);
        Parameter trigger_End = new ParameterTrigger("End").AddToFSM(fsm);
        Parameter trigger_NoPlay = new ParameterTrigger("NoPlay").AddToFSM(fsm);

        Transition transition_Pause = new Transition(state_Play, state_Pause, new ConditionTrigger(trigger_Pause)).AddToFSM(fsm);
        Transition transition_PauseToPlay = new Transition(state_Pause, state_Play, new ConditionTrigger(trigger_Play)).AddToFSM(fsm);
        Transition transition_End = new Transition(state_Play, state_End, new ConditionTrigger(trigger_End)).AddToFSM(fsm);
        Transition transition_EndToNoPlay = new Transition(state_End, state_NoPlay, new ConditionTrigger(trigger_NoPlay)).AddToFSM(fsm);
        Transition transition_NoPlayToPlay = new Transition(state_NoPlay, state_Play, new ConditionTrigger(trigger_Play)).AddToFSM(fsm);
        Transition transition_PauseToNoPlay = new Transition(state_Pause, state_NoPlay, new ConditionTrigger(trigger_NoPlay)).AddToFSM(fsm);

        fsm.Default = state_NoPlay;

        return fsm;
    }
}