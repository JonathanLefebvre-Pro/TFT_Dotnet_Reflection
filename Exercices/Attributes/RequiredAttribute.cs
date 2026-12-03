namespace Exercices.Attributes;

public class RequiredAttribute : CustomValidationAttributeBase
{
    private bool isRequired = true;

    public bool IsRequired() => isRequired;

    protected override bool IsValid(object? value)
    {
        if (value is null)
        {
            ErrorMessage = $"The property {PropertyName} is required !";
            return false;
        }

        return true;
    }

    public override bool IsValid(ValidationContext context)
    {
        PropertyName = context.PropertyName;
        return IsValid(context.Value);
    }
}
