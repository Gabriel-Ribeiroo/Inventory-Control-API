namespace Adapters.Out;

using Core.Out;
using Isopoh.Cryptography.Argon2;

public class PasswordHasher: IPasswordHasher
{

    private const int memoryCostKib = 19456;
    private const int timeCost = 2;          
    private const int parallelism = 1;

    public string Hash(string password)
    {
        var hash = Argon2.Hash(
            password,
            memoryCost: memoryCostKib, 
            timeCost: timeCost,
            parallelism: parallelism,
            type: Argon2Type.HybridAddressing
        );

        return hash; 
    }

    public bool Verify(string hash, string password) => Argon2.Verify(hash, password); 
}