using Microsoft.Extensions.DependencyInjection;
using TudoPronto.Application.Auth;
using TudoPronto.Application.Comments;
using TudoPronto.Application.Items;
using TudoPronto.Application.Lists;
using TudoPronto.Application.Sharing;
using TudoPronto.Application.Users;

namespace TudoPronto.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<ListService>();
        services.AddScoped<ItemService>();
        services.AddScoped<CommentService>();
        services.AddScoped<ShareService>();
        services.AddScoped<UserService>();
        return services;
    }
}
