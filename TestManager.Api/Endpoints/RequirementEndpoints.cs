using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;

namespace TestManager.Api.Endpoints;

public static class RequirementEndpoints
{
    public static void MapRequirementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requirements");

        group.MapGet("/", async (IRequirementRepository repo) =>
        {
            var items = await repo.GetAllAsync();
            return Results.Ok(items.Select(r =>
                new RequirementResponse(r.Id, r.Title, r.Description)));
        });

        group.MapGet("/{id:guid}", async (Guid id, IRequirementRepository repo) =>
        {
            var r = await repo.GetByIdAsync(id);
            return r is null
                ? Results.NotFound()
                : Results.Ok(new RequirementResponse(r.Id, r.Title, r.Description));
        });

        group.MapPost("/", async (CreateRequirementRequest request, IRequirementRepository repo) =>
        {
            var requirement = new Requirement(request.Title, request.Description);
            await repo.AddAsync(requirement);
            await repo.SaveChangesAsync();

            return Results.Created($"/api/requirements/{requirement.Id}",
                new RequirementResponse(requirement.Id, requirement.Title, requirement.Description));
        });

        group.MapDelete("/{id:guid}", async (Guid id, IRequirementRepository repo) =>
        {
            var requirement = await repo.GetByIdAsync(id);
            if (requirement is null)
                return Results.NotFound();

            repo.Delete(requirement);
            await repo.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapPut("/{id:guid}", async (
        Guid id, UpdateRequirementRequest request, IRequirementRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest("Title is required");

            var requirement = await repo.GetByIdAsync(id);
            if (requirement is null)
                return Results.NotFound();

            requirement.Update(request.Title.Trim(), request.Description?.Trim() ?? string.Empty);
            await repo.SaveChangesAsync();

            return Results.Ok(new RequirementResponse(requirement.Id, requirement.Title, requirement.Description));
        });
    }
}