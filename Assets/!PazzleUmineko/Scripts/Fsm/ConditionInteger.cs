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