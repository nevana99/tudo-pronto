using System.Security.Claims;
using TudoPronto.Api.Endpoints;
using TudoPronto.Application;
using TudoPronto.Application.Auth;
using TudoPronto.Application.Comments;
using TudoPronto.Application.Items;
using TudoPronto.Application.Lists;
using TudoPronto.Application.Sharing;
using TudoPronto.Application.Users;
using TudoPronto.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");

api.MapPost("/auth/register", async (RegisterRequest request, AuthService auth, CancellationToken ct) =>
    (await auth.RegisterAsync(request, ct)).ToHttp());

api.MapPost("/auth/login", async (LoginRequest request, AuthService auth, CancellationToken ct) =>
    (await auth.LoginAsync(request, ct)).ToHttp());

api.MapPost("/auth/recover", async (RecoverPasswordRequest request, AuthService auth, CancellationToken ct) =>
    (await auth.RecoverPasswordAsync(request, ct)).ToHttp());

var secure = api.MapGroup("").RequireAuthorization();

secure.MapGet("/users", async (string query, UserService users, ClaimsPrincipal principal, CancellationToken ct) =>
    Results.Ok(await users.SearchAsync(query, principal.UserId(), ct)));

secure.MapGet("/lists", async (ListService lists, ClaimsPrincipal principal, CancellationToken ct) =>
    Results.Ok(await lists.GetMineAsync(principal.UserId(), ct)));

secure.MapPost("/lists", async (CreateListRequest request, ListService lists, ClaimsPrincipal principal, CancellationToken ct) =>
    (await lists.CreateAsync(request, principal.UserId(), ct)).ToHttp());

secure.MapPost("/lists/{listId:guid}/viewers", async (Guid listId, AddViewerRequest request, ShareService sharing, ClaimsPrincipal principal, CancellationToken ct) =>
    (await sharing.AddViewerAsync(listId, request, principal.UserId(), ct)).ToHttp());

secure.MapGet("/lists/{listId:guid}/viewers", async (Guid listId, ShareService sharing, ClaimsPrincipal principal, CancellationToken ct) =>
    Results.Ok(await sharing.GetViewersAsync(listId, principal.UserId(), ct)));

secure.MapGet("/lists/{listId:guid}/items", async (Guid listId, ItemService items, ClaimsPrincipal principal, CancellationToken ct) =>
    (await items.GetByListAsync(listId, principal.UserId(), ct)).ToHttp());

secure.MapPost("/lists/{listId:guid}/items", async (Guid listId, CreateItemRequest request, ItemService items, ClaimsPrincipal principal, CancellationToken ct) =>
    (await items.CreateAsync(listId, request, principal.UserId(), ct)).ToHttp());

secure.MapPatch("/items/{itemId:guid}/status", async (Guid itemId, UpdateItemStatusRequest request, ItemService items, ClaimsPrincipal principal, CancellationToken ct) =>
    (await items.UpdateStatusAsync(itemId, request, principal.UserId(), ct)).ToHttp());

secure.MapGet("/items/{itemId:guid}/comments", async (Guid itemId, CommentService comments, ClaimsPrincipal principal, CancellationToken ct) =>
    (await comments.GetByItemAsync(itemId, principal.UserId(), ct)).ToHttp());

secure.MapPost("/items/{itemId:guid}/comments", async (Guid itemId, CreateCommentRequest request, CommentService comments, ClaimsPrincipal principal, CancellationToken ct) =>
    (await comments.CreateAsync(itemId, request, principal.UserId(), ct)).ToHttp());

app.Run();
