namespace Exercices.Attributes;

public class MaxLengthAttribute : CustomValidationAttributeBase
{
    private int maxLength;

    public MaxLengthAttribute(int length)
    {
        maxLength = length;
    }

    public int GetMaxLength() => maxLength;

    protected override bool IsValid(object? value)
    {
        switch (value)
        {
            case null:
                break;
            case string:
                if (((string)value).Length > maxLength)
                    ErrorMessage = $"The property {PropertyName}must have a number of characters less or equal to {maxLength} !";
                break;
            case int:
                if (((int)value) > maxLength)
                    ErrorMessage = $"The property {PropertyName} must have a value less or equal to {maxLength} !";
                break;
            default:
                ErrorMessage = $"The property {PropertyName} type is not yet supported !";
                break;
        }

        if (ErrorMessage is not null) return false;

        return true;
    }

    public override bool IsValid(ValidationContext context)
    {
        PropertyName = context.PropertyName;
        return IsValid(context.Value);
    }
}
