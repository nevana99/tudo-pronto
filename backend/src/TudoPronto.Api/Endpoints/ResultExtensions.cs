using TudoPronto.Application.Common;

namespace TudoPronto.Api.Endpoints;

public static class ResultExtensions
{
    public static IResult ToHttp<T>(this Result<T> result)
    {
        return result.Succeeded ? Results.Ok(result.Value) : Results.BadRequest(new { message = result.Error });
    }
}
