using System.Reflection;
using System.Text;

namespace Exercices;

public class Ex02
{
    public string Dump(object obj)
    {
        if (obj is null)
            throw new NullReferenceException();

        Type type = obj.GetType();
        Dictionary<string, string> keyValuesProperties = new Dictionary<string, string>();

        PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        foreach (PropertyInfo property in properties)
        {
            object? value = property.GetValue(obj);
            string output = "null";

            if (value is not null)
                output = value.ToString()!;

            keyValuesProperties.Add(property.Name, output);
        }

        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append(type.Name);
        stringBuilder.Append(" { ");

        int index = 0;
        foreach (KeyValuePair<string, string> keyValue in keyValuesProperties)
        {
            stringBuilder.Append(String.Format("{0} = {1}", keyValue.Key, keyValue.Value));
            index++;

            if (index < keyValuesProperties.Count)
                stringBuilder.Append(", ");
        }

        stringBuilder.Append(" }");
        return stringBuilder.ToString();
    }
}
