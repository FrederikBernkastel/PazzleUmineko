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