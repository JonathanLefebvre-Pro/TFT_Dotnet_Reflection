using System.Reflection;

namespace Exercices;

public class Ex08
{
    public static TDest Mapper<TSource, TDest>(TSource source) where TDest : new()
    {
        //Get source and destination types
        Type sourceType = typeof(TSource);
        Type destType = typeof(TDest);

        //Cache destination properties
        Dictionary<string, object?> destPropertiesWithValue = new Dictionary<string, object?>();

        //Get source properties
        PropertyInfo[] sourceProperties = sourceType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        //Loop through all source properties and check if the property exist in the destination object
        foreach (PropertyInfo sourceProperty in sourceProperties)
        {
            PropertyInfo? destProp = destType.GetProperty(sourceProperty.Name);
            //If the prop exist => store it on the dictionnary
            if (destProp is not null)
            {
                Type srcPropType = Nullable.GetUnderlyingType(sourceProperty.PropertyType) ?? sourceProperty.PropertyType;
                Type destPropType = Nullable.GetUnderlyingType(destProp.PropertyType) ?? destProp.PropertyType;

                //Check if dest prop type is the same as source prop type
                if (destPropType == srcPropType)
                    destPropertiesWithValue.Add(destProp.Name, sourceProperty.GetValue(source));
            }
        }

        //Create the destination object instance
        TDest destInstance = new TDest();
        //Loop through the properties in the dictionnary
        foreach (KeyValuePair<string, object?> keyValue in destPropertiesWithValue)
        {
            //Get the property on the destination type with the key (property name)
            //to be sure that the property exist and set the value
            PropertyInfo? destProp = destType.GetProperty(keyValue.Key);

            if (destProp is not null)
                destProp.SetValue(destInstance, keyValue.Value);
        }

        //Return the destination object instance
        return destInstance;
    }
}
