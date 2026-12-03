using Exercices.Interfaces;

namespace Exercices.Entities;

public class Command1 : ICommand
{
    public string Name => "Command One";

    public void Execute()
    {
        throw new NotImplementedException();
    }
}

public class Command2 : ICommand
{
    public string Name => "Command Two";

    public void Execute()
    {
        throw new NotImplementedException();
    }
}

public class Command3 : ICommand
{
    public string Name => "Command Three";

    public void Execute()
    {
        throw new NotImplementedException();
    }
}