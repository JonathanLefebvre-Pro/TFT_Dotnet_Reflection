using System.Reflection;

namespace Exercices;

public class Ex05
{
    public bool InvokeMethod(object obj, string methodName)
    {
        Type type = obj.GetType();

        MethodInfo[] methods = type.GetMethods(BindingFlags.Public
        | BindingFlags.Instance
        | BindingFlags.DeclaredOnly);

        MethodInfo? method = methods.SingleOrDefault(m => m.Name == methodName);

        if (method is null || method.GetParameters().Length > 0) return false;

        if (method.ReturnType == typeof(void))
            method.Invoke(obj, null);
        else
        {
            object? result = method.Invoke(obj, null);
            Console.WriteLine("Resume : {0}", result?.ToString());
        }
        return true;
    }
}
