using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Parameter
{
    public string Name { get; }

    public Parameter(string name) => Name = name;

    public Parameter AddToFSM(FSM fsm)
    {
        fsm.AddParameter(this);

        return this;
    }
}

public class ParameterFloat : Parameter
{
    public float Value { get; set; }

    public ParameterFloat(string name) : base(name) { }
}

public class ParameterInteger : Parameter
{
    public int Value { get; set; }

    public ParameterInteger(string name) : base(name) { }
}

public class ParameterBool : Parameter
{
    public bool Value { get; set; }

    public ParameterBool(string name) : base(name) { }
}

public class ParameterTrigger : Parameter
{
    public bool Value { get; set; }

    public ParameterTrigger(string name) : base(name) { }
}

public class FSM : IService
{
    private FsmState stateCurrent { get; set; }

    public FsmState Default { get; set; }
    public List<FsmState> States { get; set; } = new();
    public Dictionary<string, Parameter> Parameters { get; set; } = new();
    public List<Transition> Transitions { get; set; } = new();

    private Type _typeDebug { get; }

    public FSM(Type typeDebug)
    {
        _typeDebug = typeDebug;
    }

    public void Initialize()
    {
        foreach (var s in States)
        {
            s._Initialize(_typeDebug);
        }
    }

    public void Dispose()
    {
        foreach (var s in States)
        {
            s._Dispose(_typeDebug);
        }
    }

    public void Start()
    {
        SetState(Default);
    }

    public void Next()
    {
        Check();
    }

    public void Stop()
    {
        SetState(null);
    }

    public void AddState(params FsmState[] states)
    {
        foreach (var s in states)
        {
            States.Add(s);
        }
    }

    public void AddState(FsmState state)
    {
        States.Add(state);
    }
    
    public void AddParameter(params Parameter[] parameters)
    {
        foreach (var s in parameters)
        {
            Parameters.Add(s.Name, s);
        }
    }

    public void AddParameter(Parameter parameter)
    {
        Parameters.Add(parameter.Name, parameter);
    }

    public void AddTransition(params Transition[] transitions)
    {
        foreach (var s in transitions)
        {
            if (s.FromTarget == null && s.Conditions.Any())
            {
                throw new System.Exception();
            }
            
            Transitions.Add(s);
        }
    }

    public void AddTransition(Transition transition)
    {
        if (transition.FromTarget == null && transition.Conditions.Any())
        {
            throw new System.Exception();
        }

        Transitions.Add(transition);
    }

    private void SetState(FsmState newState)
    {
        stateCurrent?._Exit(_typeDebug);

        stateCurrent = newState;

        stateCurrent?._Enter(_typeDebug);
    }

    private void Check()
    {
        foreach (var s in Transitions)
        {
            bool flag = true;

            foreach (var j in s.Conditions)
            {
                if (!j.IsNext())
                {
                    flag = false;

                    break;
                }
            }

            if (flag && s.FromTarget == stateCurrent)
            {
                foreach (var j in s.Conditions)
                {
                    j.Reset();
                }

                SetState(s.ToTarget);

                return;
            }
        }
    }

    public void SetFloat(string name, float val)
    {
        if (Parameters.ContainsKey(name))
        {
            if (Parameters[name] is ParameterFloat)
            {
                (Parameters[name] as ParameterFloat).Value = val;

                Check();
            }
        }
    }

    public void SetInteger(string name, int val)
    {
        if (Parameters.ContainsKey(name))
        {
            if (Parameters[name] is ParameterInteger)
            {
                (Parameters[name] as ParameterInteger).Value = val;

                Check();
            }
        }
    }

    public void SetBool(string name, bool val)
    {
        if (Parameters.ContainsKey(name))
        {
            if (Parameters[name] is ParameterBool)
            {
                (Parameters[name] as ParameterBool).Value = val;

                Check();
            }
        }
    }

    public void SetTrigger(string name)
    {
        if (Parameters.ContainsKey(name))
        {
            if (Parameters[name] is ParameterTrigger)
            {
                (Parameters[name] as ParameterTrigger).Value = true;

                Check();
            }
        }
    }
}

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

public abstract class Condition
{
    public abstract bool IsNext();
    public abstract void Reset();
}

public class ConditionTrigger : Condition
{
    public ParameterTrigger Trigger { get; }

    public ConditionTrigger(Parameter trigger) => Trigger = (ParameterTrigger)trigger;

    public override bool IsNext()
    {
        return Trigger.Value;
    }

    public override void Reset()
    {
        Trigger.Value = false;
    }
}

public class ConditionFloat : Condition
{
    public enum Mode
    {
        Greater,
        Less,
    }
    
    public ParameterFloat Float { get; }
    public Mode ModeType { get; }
    public float Value { get; }

    public ConditionFloat(Parameter _float, Mode modeType, float val)
    {
        Float = (ParameterFloat)_float;
        ModeType = modeType;
        Value = val;
    }

    public override bool IsNext()
    {
        return ModeType == Mode.Greater ? Float.Value > Value : Float.Value < Value;
    }

    public override void Reset()
    {
        
    }
}

public class ConditionInteger : Condition
{
    public enum Mode
    {
        Greater,
        Less,
        Equals,
        NotEqual,
    }

    public ParameterInteger Integer { get; }
    public Mode ModeType { get; }
    public int Value { get; }

    public ConditionInteger(Parameter integer, Mode modeType, int val)
    {
        Integer = (ParameterInteger)integer;
        ModeType = modeType;
        Value = val;
    }

    public override bool IsNext()
    {
        return 
            ModeType == Mode.Greater ? Integer.Value > Value : 
            ModeType == Mode.Less ? Integer.Value < Value : 
            ModeType == Mode.Equals ? Integer.Value == Value : 
            Integer.Value != Value;
    }

    public override void Reset()
    {

    }
}

public class ConditionBool : Condition
{
    public ParameterBool Bool { get; }
    public bool Value { get; }

    public ConditionBool(Parameter _bool, bool val)
    {
        Bool = (ParameterBool)_bool;
        Value = val;
    }

    public override bool IsNext()
    {
        return Bool.Value == Value;
    }

    public override void Reset()
    {

    }
}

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