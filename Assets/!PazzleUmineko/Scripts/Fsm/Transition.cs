using System.Collections.Generic;

public class Transition
{
    public FsmState FromTarget { get; }
    public FsmState ToTarget { get; }

    public List<Condition> Conditions { get; }

    public Transition(FsmState fromTarget, FsmState toTarget, params Condition[] conditions)
    {
        FromTarget = fromTarget;
        ToTarget = toTarget;

        Conditions = new(conditions);
    }

    public Transition AddToFSM(FSM fsm)
    {
        fsm.AddTransition(this);

        return this;
    }
}