namespace Core.Usecases.Users.Register;

public sealed record RegisterCommand(string Email, string Password, string Name);
