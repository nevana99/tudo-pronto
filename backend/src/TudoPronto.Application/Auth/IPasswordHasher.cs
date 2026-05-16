namespace TudoPronto.Application.Auth;

public interface IPasswordHasher
{
    string Hash(string value);
    bool Verify(string hash, string value);
}
