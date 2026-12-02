using System.Reflection;

namespace Exercices;

public class Ex04
{
    public void SetPrivateField(object obj, string fieldName, object value)
    {
        if (obj is null)
            throw new NullReferenceException();

        Type type = obj.GetType();

        FieldInfo[] fields = type.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        FieldInfo? field = fields.SingleOrDefault(f => f.Name == fieldName);
        if (field is null)
            throw new Exception(string.Format("Unknown field in the type {0}", type));

        Console.WriteLine("Private field value before : {0}", field.GetValue(obj));

        field.SetValue(obj, Convert.ChangeType(value, field.FieldType));

        Console.WriteLine("Private field value after : {0}", field.GetValue(obj));
    }
}
