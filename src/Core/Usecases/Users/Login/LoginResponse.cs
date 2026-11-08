namespace Core.Usecases.Users.Login;

public sealed record LoginResponse(string Token, DateTime ExpiresAt); 

