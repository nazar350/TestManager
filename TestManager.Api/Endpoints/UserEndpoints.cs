using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;

namespace TestManager.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users");

        group.MapGet("/", async (string? role, IUserRepository users) =>
        {
            var all = await users.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(role))
            {
                if (!Enum.TryParse<UserRole>(role, ignoreCase: true, out var filter)
                    || !Enum.IsDefined(filter))
                    return Results.BadRequest("Role must be: Tester or Developer");

                all = all.Where(u => u.Role == filter).ToList();
            }

            return Results.Ok(all.Select(ToResponse));
        });

        group.MapPost("/", async (CreateUserRequest request, IUserRepository users) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest("Name is required");

            if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role)
                || !Enum.IsDefined(role))
                return Results.BadRequest("Role must be: Tester or Developer");

            var user = new User(request.Name.Trim(), role);
            await users.AddAsync(user);
            await users.SaveChangesAsync();

            return Results.Created($"/api/users/{user.Id}", ToResponse(user));
        });
    }

    private static UserResponse ToResponse(User u) => new(u.Id, u.Name, u.Role.ToString());
}