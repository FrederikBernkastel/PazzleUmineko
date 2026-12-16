using System;
using UnityEngine;

public abstract class FsmState
{
    protected readonly FSM fsm;

    public FsmState(FSM fsm)
    {
        this.fsm = fsm;
    }

    public FsmState AddToFSM(FSM fsm)
    {
        fsm.AddState(this);

        return this;
    }

    private protected virtual void Enter() { }
    private protected virtual void Exit() { }
    private protected virtual void Initialize() { }
    private protected virtual void Dispose() { }

    public void _Enter(Type typeDebug)
    {
        Debug.Log($"<color={Consts.YELLOW_COLOR}>[{DateTime.Now}] [{typeDebug.Name}] [{this.GetType().Name}] [Enter]</color>");

        Enter();
    }

    public void _Exit(Type typeDebug)
    {
        Debug.Log($"<color={Consts.YELLOW_COLOR}>[{DateTime.Now}] [{typeDebug.Name}] [{this.GetType().Name}] [Exit]</color>");

        Exit();
    }

    public void _Initialize(Type typeDebug)
    {
        Debug.Log($"<color={Consts.YELLOW_COLOR}>[{DateTime.Now}] [{typeDebug.Name}] [{this.GetType().Name}] [Initialize]</color>");

        Initialize();
    }

    public void _Dispose(Type typeDebug)
    {
        Debug.Log($"<color={Consts.YELLOW_COLOR}>[{DateTime.Now}] [{typeDebug.Name}] [{this.GetType().Name}] [Dispose]</color>");

        Dispose();
    }
}