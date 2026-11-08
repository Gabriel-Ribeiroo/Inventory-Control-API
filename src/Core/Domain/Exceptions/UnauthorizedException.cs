namespace Core.Domain.Exceptions;

public sealed class UnauthorizedException(string message) : DomainException("UNAUTHORIZED_ERROR", message) {}
