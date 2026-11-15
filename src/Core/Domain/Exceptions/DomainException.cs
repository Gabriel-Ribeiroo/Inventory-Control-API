namespace Core.Domain.Exceptions;

public abstract class DomainException(
    string code = "DOMAIN_ERROR", 
    string message = "Um ou mais erros de domínio foram encontrados.", 
    List<string>? errors = null
) : Exception(message) {
    public string Code { get; init; } = code;
    public List<string>? Errors { get; init; } = errors ?? [message]; 
}