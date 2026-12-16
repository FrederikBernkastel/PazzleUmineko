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