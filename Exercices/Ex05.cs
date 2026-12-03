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

        object[] parameters = new Object[method.GetParameters().Length];
        ParameterInfo[] parameterInfos = method.GetParameters();
        for (int i = 0; i < parameters.Length; i++)
        {
            parameters[i] = Convert.ChangeType(args[i], parameterInfos[i].ParameterType);
        }

        if (method.ReturnType == typeof(void))
        {
            method.Invoke(obj, parameters);
        }
        else
        {
            object? result = method.Invoke(obj, parameters);
            Console.WriteLine("Resume : {0}", result?.ToString());
        }
        return true;
    }
}
