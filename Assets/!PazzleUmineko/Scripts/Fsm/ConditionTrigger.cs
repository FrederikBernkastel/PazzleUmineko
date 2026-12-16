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