namespace Core.Domain.Exceptions;

public sealed class ValidationException(
    string message = "One or more validation errors found", 
    List<string>? errors = null
) : DomainException("VALIDATION_ERROR", message, errors) {}