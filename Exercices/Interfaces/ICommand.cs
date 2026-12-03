namespace Exercices.Interfaces;

public interface ICommand
{
    string Name { get; }
    void Execute();
}