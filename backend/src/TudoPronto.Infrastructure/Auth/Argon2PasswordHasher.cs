using Isopoh.Cryptography.Argon2;
using TudoPronto.Application.Auth;

namespace TudoPronto.Infrastructure.Auth;

public sealed class Argon2PasswordHasher : IPasswordHasher
{
    public string Hash(string value)
    {
        return Argon2.Hash(value);
    }

    public bool Verify(string hash, string value)
    {
        return Argon2.Verify(hash, value);
    }
}
