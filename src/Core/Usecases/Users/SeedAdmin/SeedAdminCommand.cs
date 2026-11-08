namespace Core.Usecases.Users.SeedAdmin;

public sealed record SeedAdminCommand(string? Email, string? Password, string? Name);
