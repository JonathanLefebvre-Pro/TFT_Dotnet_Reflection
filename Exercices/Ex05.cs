using System.Reflection;

namespace Exercices;

public class Ex05
{
    public bool InvokeMethod(object obj, string methodName, params object[] args)
    {
        Type type = obj.GetType();

        MethodInfo[] methods = type.GetMethods(BindingFlags.Public
        | BindingFlags.Instance
        | BindingFlags.DeclaredOnly);

        MethodInfo? method = methods.SingleOrDefault(m => m.Name == methodName);

        if (method is null || method.GetParameters().Length != args.Length) return false;

        //TODO : Convert type
        if (method.ReturnType == typeof(void))
            method.Invoke(obj, args);
        else
        {
            object? result = method.Invoke(obj, args);
            Console.WriteLine("Resume : {0}", result?.ToString());
        }
        return true;
    }
}
