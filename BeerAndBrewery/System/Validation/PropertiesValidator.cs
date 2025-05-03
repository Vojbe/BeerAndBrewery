using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BeerAndBrewery.System.Validation;

/// <summary>
/// In the sense of a generic validator for base type properties.
/// </summary>
public static partial class PropertiesValidator
{
    private static readonly Dictionary<Type, Func<string, object?, ValidationAttribute, ValidationIssue?>> _validations =
        new()
        {
            { typeof(RequiredAttribute), ValidRequired },
            { typeof(StringLengthAttribute), ValidStringLength },
            { typeof(EmailAddressAttribute), ValidEmail }
        };

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    public static IEnumerable<ValidationIssue> Validate(object objectToValidate)
    {
        var properties = objectToValidate.GetType().GetProperties();

        foreach (var property in properties)
        {
            var attributes = property.GetCustomAttributes(false);
            if (attributes.Length < 1)
            { continue; }

            foreach (var attribute in attributes)
            {
                var type = attribute.GetType();
                if (attribute is not ValidationAttribute validAttribute || !_validations.ContainsKey(type))
                { continue; }
                var result = _validations[type].Invoke(property.Name, property.GetValue(objectToValidate), validAttribute);
                if (result is not null)
                {
                    yield return result;
                }
            }
        }
    }

    private static ValidationIssue? ValidRequired(string name, object? value, ValidationAttribute attribute)
    {
        if (value is null)
        {
            return new ValidationIssue(name, ValidationIssueType.MissingValue);
        }
        if (value is string stringValue && string.IsNullOrWhiteSpace(stringValue))
        {
            return new ValidationIssue(name, ValidationIssueType.InvalidValue);
        }
        return null;
    }

    private static ValidationIssue? ValidStringLength(string name, object? value, ValidationAttribute attribute)
    {
        if (attribute is not StringLengthAttribute stringLengthAttribute)
        { return null; }

        // Not mandatory case
        if (value is null && stringLengthAttribute.MinimumLength == 0)
        { return null; }

        if (value is null
            || value is not string stringPropertyValue
            || stringPropertyValue.Length > stringLengthAttribute.MaximumLength
            || stringPropertyValue.Length < stringLengthAttribute.MinimumLength)
        {
            return new ValidationIssue(name, ValidationIssueType.InvalidValue);
        }

        return null;
    }

    private static ValidationIssue? ValidEmail(string name, object? value, ValidationAttribute attribute)
    {
        if (value is not null && value is string stringValue && !EmailRegex().IsMatch(stringValue))
        {
            return new ValidationIssue(name, ValidationIssueType.InvalidValue);
        }

        return null;
    }
}
