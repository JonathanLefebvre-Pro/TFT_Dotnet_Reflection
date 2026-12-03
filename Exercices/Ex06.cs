using System.Reflection;
using Exercices.Attributes;

namespace Exercices;

public class Ex06
{
    public List<string> Validate(object obj)
    {
        List<string> errors = new List<string>();
        Type type = obj.GetType();

        //Get all properties
        PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        //Loop through all properties and get all attributes for each property
        foreach (PropertyInfo property in properties)
        {
            IEnumerable<CustomValidationAttributeBase> attributes = property.GetCustomAttributes<CustomValidationAttributeBase>();

            foreach (CustomValidationAttributeBase attributeBase in attributes)
            {
                bool isValid = attributeBase.IsValid(ValidationContext.Create(property.Name, property.GetValue(obj)));
                if (!isValid)
                    errors.Add(attributeBase.ErrorMessage!);
            }
        }

        return errors;
    }
}
