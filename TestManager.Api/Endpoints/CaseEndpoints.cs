using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
// + using на namespace TestCase

namespace TestManager.Api.Endpoints;

public static class CaseEndpoints
{
    public static void MapCaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cases");

        group.MapGet("/{id:guid}", async (Guid id, ITestCaseRepository cases) =>
        {
            var testCase = await cases.GetByIdAsync(id);
            return testCase is null ? Results.NotFound() : Results.Ok(ToResponse(testCase));
        });

        group.MapPost("/", async (
            CreateCaseRequest request,
            ITestCaseRepository cases,
            ITestSuiteRepository suites,
            IRequirementRepository requirements) =>
        {
            var suite = await suites.GetByIdAsync(request.SuiteId);
            if (suite is null)
                return Results.BadRequest($"Suite {request.SuiteId} not found");

            var testCase = new TestCase(request.Title, request.Steps, request.ExpectedResult);
            suite.AddChild(testCase);   // виставляє testCase.SuiteId

            foreach (var requirementId in request.RequirementIds ?? new List<Guid>())
            {
                var requirement = await requirements.GetByIdAsync(requirementId);
                if (requirement is null)
                    return Results.BadRequest($"Requirement {requirementId} not found");

                testCase.LinkRequirement(requirement);
            }

            await cases.AddAsync(testCase);
            await cases.SaveChangesAsync();

            return Results.Created($"/api/cases/{testCase.Id}", ToResponse(testCase));
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ITestCaseRepository cases,
            IResultRepository results) =>
        {
            var testCase = await cases.GetByIdAsync(id);
            if (testCase is null)
                return Results.NotFound();

            var hasHistory = (await results.GetAllAsync()).Any(r => r.TestCaseId == id);
            if (hasHistory)
                return Results.Conflict("Кейс має історію виконання, тому його не можна видалити");

            cases.Delete(testCase);
            await cases.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateCaseRequest request,
            ITestCaseRepository cases,
            IRequirementRepository requirements) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest("Title is required");

            var testCase = await cases.GetByIdAsync(id);
            if (testCase is null)
                return Results.NotFound();

            var linked = new List<Requirement>();
            foreach (var requirementId in (request.RequirementIds ?? new List<Guid>()).Distinct())
            {
                var requirement = await requirements.GetByIdAsync(requirementId);
                if (requirement is null)
                    return Results.BadRequest($"Requirement {requirementId} not found");

                linked.Add(requirement);
            }

            testCase.Update(
                request.Title.Trim(),
                request.Steps?.Trim() ?? string.Empty,
                request.ExpectedResult?.Trim() ?? string.Empty);
            testCase.SetRequirements(linked);

            await cases.SaveChangesAsync();
            return Results.Ok(ToResponse(testCase));
        });
    }

    private static CaseResponse ToResponse(TestCase c) => new(
        c.Id, c.Title, c.Steps, c.ExpectedResult, c.SuiteId,
        c.Requirements.Select(r => new RequirementResponse(r.Id, r.Title, r.Description)).ToList());
}