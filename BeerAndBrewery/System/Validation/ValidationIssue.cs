namespace BeerAndBrewery.System.Validation;

public enum ValidationIssueType
{
    MissingValue,
    InvalidValue,
    AtLeastOneRequired,
    Duplicate,
    InUse,
    InvalidCombination,
    InvalidState,
    ContextLengthExceeded
}

public record ValidationIssue(string MemberName, ValidationIssueType IssueType);
