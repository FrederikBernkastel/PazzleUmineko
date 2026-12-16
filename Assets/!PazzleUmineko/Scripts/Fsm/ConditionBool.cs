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