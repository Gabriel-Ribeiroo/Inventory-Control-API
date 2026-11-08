namespace CoreT.Usecases.Users;

using Core.Out;

public sealed class FakePasswordHasher : IPasswordHasher 
{

    public string Hash(string password) => $"hashed-{password}";
    public bool Verify(string hash, string password) => hash == $"hashed-{password}"; 

}