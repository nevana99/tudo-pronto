using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Application.Auth;

public sealed class AuthService(IAppDbContext db, IPasswordHasher hasher, ITokenService tokens)
{
    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var userName = request.UserName.Trim().ToLowerInvariant();
        var name = request.Name.Trim();
        if (name.Length < 2)
        {
            return Result<AuthResponse>.Fail("O nome precisa ter pelo menos 2 caracteres.");
        }

        if (userName.Length < 3)
        {
            return Result<AuthResponse>.Fail("O username precisa ter pelo menos 3 caracteres.");
        }

        if (await db.Users.AnyAsync(user => user.UserName == userName, ct))
        {
            return Result<AuthResponse>.Fail("Esse username ja esta em uso.");
        }

        var user = new User
        {
            Name = name,
            UserName = userName,
            PasswordHash = hasher.Hash(request.Password),
            SecretQuestion = request.SecretQuestion.Trim(),
            SecretAnswerHash = hasher.Hash(request.SecretAnswer.Trim().ToLowerInvariant())
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return Result<AuthResponse>.Ok(new AuthResponse(user.Id, user.Name, user.UserName, tokens.Create(user.Id, user.UserName)));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var userName = request.UserName.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(user => user.UserName == userName, ct);
        if (user is null || !hasher.Verify(user.PasswordHash, request.Password))
        {
            return Result<AuthResponse>.Fail("Username ou senha invalidos.");
        }

        return Result<AuthResponse>.Ok(new AuthResponse(user.Id, user.Name, user.UserName, tokens.Create(user.Id, user.UserName)));
    }

    public async Task<Result<bool>> RecoverPasswordAsync(RecoverPasswordRequest request, CancellationToken ct = default)
    {
        var userName = request.UserName.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(user => user.UserName == userName, ct);
        if (user is null
            || !string.Equals(user.SecretQuestion, request.SecretQuestion.Trim(), StringComparison.Ordinal)
            || !hasher.Verify(user.SecretAnswerHash, request.SecretAnswer.Trim().ToLowerInvariant()))
        {
            return Result<bool>.Fail("Resposta secreta invalida.");
        }

        user.PasswordHash = hasher.Hash(request.NewPassword);
        await db.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }
}
