namespace TudoPronto.Application.Auth;

public interface ITokenService
{
    string Create(Guid userId, string userName);
}
