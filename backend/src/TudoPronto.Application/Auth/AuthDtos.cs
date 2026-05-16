namespace TudoPronto.Application.Auth;

public sealed record RegisterRequest(string Name, string UserName, string Password, string SecretQuestion, string SecretAnswer);
public sealed record LoginRequest(string UserName, string Password);
public sealed record RecoverPasswordRequest(string UserName, string SecretQuestion, string SecretAnswer, string NewPassword);
public sealed record AuthResponse(Guid UserId, string Name, string UserName, string Token);
