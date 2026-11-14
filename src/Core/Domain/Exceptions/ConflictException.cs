

namespace Core.Domain.Exceptions;

public sealed class ConflictException(string message) : DomainException("CONFLICT_ERROR", message) {}
