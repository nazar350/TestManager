using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
// + using на namespace-и TestRun і Result

namespace TestManager.Api.Endpoints;

public static class RunEndpoints
{
    public static void MapRunEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/runs");

        group.MapGet("/", async (ITestRunRepository runs) =>
        {
            var all = await runs.GetAllAsync();
            return Results.Ok(all.Select(ToResponse));
        });

        group.MapPost("/", async (
            CreateRunRequest request,
            ITestRunRepository runs,
            ITestCaseRepository cases,
            IUserRepository users) =>
        {
            if (request.CaseIds is null || request.CaseIds.Count == 0)
                return Results.BadRequest("A run must contain at least one test case");

            if (request.AssignedTesterId is Guid testerId
                && await users.GetByIdAsync(testerId) is null)
                return Results.BadRequest($"User {testerId} not found");

            var run = new TestRun(request.Name, request.BuildVersion, request.AssignedTesterId);

            foreach (var caseId in request.CaseIds.Distinct())
            {
                var testCase = await cases.GetByIdAsync(caseId);
                if (testCase is null)
                    return Results.BadRequest($"Test case {caseId} not found");

                run.AddResult(new Result(testCase));
            }

            await runs.AddAsync(run);
            await runs.SaveChangesAsync();

            return Results.Created($"/api/runs/{run.Id}", ToResponse(run));
        });

        group.MapGet("/{id:guid}/results", async (
            Guid id, ITestRunRepository runs, IResultRepository results) =>
        {
            if (await runs.GetByIdAsync(id) is null)
                return Results.NotFound();

            var items = await results.GetByTestRunAsync(id);

            return Results.Ok(items
                .OrderBy(r => r.TestCase.Title)
                .Select(r => new ResultResponse(
                    r.Id, r.TestCaseId, r.TestCase.Title,
                    r.Status.ToString(), r.Comment, r.ExecutedAt, r.Defects.Count)));
        });
    }

    private static RunResponse ToResponse(TestRun r) =>
        new(r.Id, r.Name, r.BuildVersion, r.CreatedAt, r.AssignedTesterId);
}