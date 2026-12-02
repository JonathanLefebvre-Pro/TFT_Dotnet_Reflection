using System.Reflection;

namespace Exercices;

public class Ex03
{
    public void DefineValue(object obj, string propertyName, string value)
    {
        if (obj is null)
            throw new NullReferenceException();

        Type objectType = obj.GetType();

        PropertyInfo[] properties = objectType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        PropertyInfo? prop = properties.SingleOrDefault(p => p.Name == propertyName);
        if (prop is null || !prop.CanWrite)
            throw new InvalidDataException();

        Console.WriteLine("Value before : {0}", prop.GetValue(obj));

        Type newType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
        object? convertedValue = (value == null) ? null : Convert.ChangeType(value, newType);

        prop.SetValue(obj, convertedValue, null);

        Console.WriteLine("Value after : {0}", convertedValue ?? "null");
    }
}
