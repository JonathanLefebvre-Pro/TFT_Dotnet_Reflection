namespace Exercices.Attributes;


[AttributeUsage(AttributeTargets.Property)]
public abstract class CustomValidationAttributeBase : Attribute
{
    public string? ErrorMessage { get; protected set; } = null;
    protected string PropertyName { get; set; } = string.Empty;

    protected abstract bool IsValid(object? value);

    public abstract bool IsValid(ValidationContext context);
}
