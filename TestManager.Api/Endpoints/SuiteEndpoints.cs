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

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ITestSuiteRepository suites,
            IResultRepository results) =>
        {
            var suite = await suites.GetByIdAsync(id);
            if (suite is null)
                return Results.NotFound();

            var tree = await suites.GetTreeAsync(id);
            var caseIds = new HashSet<Guid>();
            CollectCaseIds(tree, caseIds);

            var hasHistory = (await results.GetAllAsync()).Any(r => caseIds.Contains(r.TestCaseId));
            if (hasHistory)
                return Results.Conflict("У сьюті є кейси з історією виконання, тому його не можна видалити");

            suites.Delete(suite);   // підсьюти й кейси видалить база каскадом
            await suites.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapPut("/{id:guid}", async (
            Guid id, UpdateSuiteRequest request, ITestSuiteRepository suites) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest("Name is required");

            var suite = await suites.GetByIdAsync(id);
            if (suite is null)
                return Results.NotFound();

            suite.Update(request.Name.Trim(), request.Description?.Trim() ?? string.Empty);
            await suites.SaveChangesAsync();

            return Results.Ok(new SuiteResponse(suite.Id, suite.Name, suite.Description, suite.ParentSuiteId));
        });
    }

    private static void CollectCaseIds(ITestComponent node, HashSet<Guid> ids)
    {
        switch (node)
        {
            case TestCase testCase:
                ids.Add(testCase.Id);
                break;
            case TestSuite suite:
                foreach (var child in suite.GetChildren())
                    CollectCaseIds(child, ids);
                break;
        }
    }

    private static TreeNodeResponse ToNode(ITestComponent component) => component switch
    {
        TestSuite s => new TreeNodeResponse(s.Id, s.Name, "suite",
            s.GetChildren().Select(ToNode).ToList()),
        TestCase c => new TreeNodeResponse(c.Id, c.Name, "case", new List<TreeNodeResponse>()),
        _ => throw new InvalidOperationException("Unknown component type")
    };
}