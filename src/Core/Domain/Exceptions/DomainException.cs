namespace Core.Domain.Exceptions;

public abstract class DomainException(
    string code = "DOMAIN_ERROR", 
    string message = "One or more domain errors found", 
    List<string>? errors = null
) : Exception(message) {
    public string Code { get; init; } = code;
    public List<string>? Errors { get; init; } = errors ?? [message]; 
}