using System.Reflection;

namespace Exercices;

public class Ex01
{
    public void DescribeType(Type type)
    {
        if (type is null)
            throw new NullReferenceException();

        //Display complete name, namespace, base type
        Console.WriteLine("CompleteName : {0}, Namespace : {1}, BaseType : {2}", type.FullName, type.Namespace, type.BaseType);

        //Display all interfaces
        Type[] interfaceTypes = type.GetInterfaces();
        if (interfaceTypes is null || interfaceTypes.Length is 0)
            Console.WriteLine("This type does not implement any interfaces !");
        else
        {
            foreach (Type interfaceType in interfaceTypes)
            {
                Console.WriteLine("Interfaces : {0}", interfaceType.FullName);
            }
        }

        //Display public properties and their types
        PropertyInfo[] publicPropsInfo = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        if (publicPropsInfo is null || publicPropsInfo.Length is 0)
            Console.WriteLine("This type does not have any public properties");
        else
        {
            foreach (PropertyInfo info in publicPropsInfo)
            {
                Console.WriteLine("Public property : {0} - Type : {1}", info.Name, info.PropertyType);
            }
        }

        //Display public methods without inherited ones from object class
        MethodInfo[] publicMethodsInfo = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (publicMethodsInfo is null || publicMethodsInfo.Length is 0)
            Console.WriteLine("This type does not have public methods");
        else
        {
            foreach (MethodInfo info in publicMethodsInfo)
            {
                if (!info.IsSpecialName)
                    Console.WriteLine("Public Method : {0}", info.Name);
            }
        }
    }
}
