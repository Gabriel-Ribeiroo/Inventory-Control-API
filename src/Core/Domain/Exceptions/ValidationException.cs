namespace Core.Domain.Exceptions;

public sealed class ValidationException(
    string message = "Um ou mais erros de validação foram encontrados.", 
    List<string>? errors = null
) : DomainException("VALIDATION_ERROR", message, errors) {}