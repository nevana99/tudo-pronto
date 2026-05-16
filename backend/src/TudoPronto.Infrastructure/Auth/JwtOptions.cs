namespace TudoPronto.Infrastructure.Auth;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "TudoPronto";
    public string Audience { get; set; } = "TudoPronto.App";
    public string Key { get; set; } = "troque-esta-chave-em-producao-com-no-minimo-32-caracteres";
    public int ExpirationHours { get; set; } = 72;
}
