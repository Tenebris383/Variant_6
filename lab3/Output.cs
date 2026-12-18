namespace Lab3;

public abstract class Output
{
    public string Name { get; }

    protected Output(string name)
    {
        Name = name;
    }
}
