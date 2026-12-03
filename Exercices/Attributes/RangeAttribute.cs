namespace Exercices.Attributes;

public class RangeAttribute : CustomValidationAttributeBase
{
    private int rangeMin;
    private int rangeMax;

    public RangeAttribute(int min, int max)
    {
        rangeMin = min;
        rangeMax = max;
    }

    public int GetMinRange() => rangeMin;
    public int GetMaxRange() => rangeMax;

    protected override bool IsValid(object? value)
    {
        switch (value)
        {
            case null:
                break;
            case string:
                if (((string)value).Length < rangeMin || ((string)value).Length > rangeMax)
                    ErrorMessage = $"The property {PropertyName} must have a number of characters between {rangeMin} and {rangeMax}!";
                break;
            case int:
                if (((int)value) < rangeMin || ((int)value) > rangeMax)
                    ErrorMessage = $"The property {PropertyName} must have a value between {rangeMin} and {rangeMax}!";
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
