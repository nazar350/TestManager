using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
// + using на namespace-и TestSuite, TestCase, ITestComponent

namespace TestManager.Api.Endpoints;

public static class SuiteEndpoints
{
    public static void MapSuiteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/suites");

        group.MapGet("/", async (ITestSuiteRepository suites) =>
        {
            var all = await suites.GetAllAsync();
            return Results.Ok(all.Select(s =>
                new SuiteResponse(s.Id, s.Name, s.Description, s.ParentSuiteId)));
        });

        group.MapPost("/", async (CreateSuiteRequest request, ITestSuiteRepository suites) =>
        {
            var suite = new TestSuite(request.Name, request.Description);

            if (request.ParentSuiteId is Guid parentId)
            {
                var parent = await suites.GetByIdAsync(parentId);
                if (parent is null)
                    return Results.BadRequest($"Parent suite {parentId} not found");

                parent.AddChild(suite);   // виставляє suite.ParentSuiteId
            }

            await suites.AddAsync(suite);
            await suites.SaveChangesAsync();

            return Results.Created($"/api/suites/{suite.Id}",
                new SuiteResponse(suite.Id, suite.Name, suite.Description, suite.ParentSuiteId));
        });

        group.MapGet("/{id:guid}/tree", async (Guid id, ITestSuiteRepository suites) =>
        {
            try
            {
                var tree = await suites.GetTreeAsync(id);
                return Results.Ok(ToNode(tree));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });
    }

    private static TreeNodeResponse ToNode(ITestComponent component) => component switch
    {
        TestSuite s => new TreeNodeResponse(s.Id, s.Name, "suite",
            s.GetChildren().Select(ToNode).ToList()),
        TestCase c => new TreeNodeResponse(c.Id, c.Name, "case", new List<TreeNodeResponse>()),
        _ => throw new InvalidOperationException("Unknown component type")
    };
}