using Exercices.Interfaces;

namespace Exercices;

public class Ex07
{
    public void List()
    {
        List<object?> list = new List<object?>();
        Type[] types = typeof(Program).Assembly.GetTypes().Where(type =>
            type is
            {
                IsClass: true,
                IsAbstract: false,
                IsInterface: false,
                IsGenericType: false
            }
            && type.IsAssignableTo(typeof(ICommand)))
            .ToArray();
        foreach (Type type in types)
        {
            list.Add(Activator.CreateInstance(type));
        }

        foreach (object? obj in list)
        {
            Console.WriteLine(obj?.GetType().ToString());
        }
    }
}
