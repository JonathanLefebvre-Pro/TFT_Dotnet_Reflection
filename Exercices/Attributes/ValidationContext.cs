namespace Exercices.Attributes;

public sealed class ValidationContext
{
    private readonly object? _value;
    private readonly string _propertyName = string.Empty;

    public object? Value => _value;
    public string PropertyName => _propertyName;

    private ValidationContext(string propName, object? propVal)
    {
        _value = propVal;
        _propertyName = propName;
    }

    public static ValidationContext Create(string propertyName, object? propertyValue)
    {
        return new ValidationContext(propertyName, propertyValue);
    }
}
