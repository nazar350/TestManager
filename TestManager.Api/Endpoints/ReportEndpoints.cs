using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.Visitor;
// + using: TestManager.Domain.Entities і namespace Visitor-ів (Ctrl+. підкаже)

namespace TestManager.Api.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports");

        group.MapGet("/traceability", async (
            Guid? suiteId,
            ITestSuiteRepository suites,
            IResultRepository results,
            IRequirementRepository requirements) =>
        {
            var trees = await LoadTreesAsync(suiteId, suites);
            if (trees is null)
                return Results.NotFound();

            var allResults = await results.GetAllWithDetailsAsync();
            var allRequirements = await requirements.GetAllAsync();

            var visitor = new TraceabilityMatrixVisitor(allResults, allRequirements);
            foreach (var tree in trees)
                tree.Accept(visitor);

            var rows = visitor.GetMatrix().Select(r => new TraceabilityRowResponse(
                r.RequirementId,
                r.RequirementTitle,
                r.TestCaseId,
                r.TestCaseTitle,
                r.LastStatus?.ToString(),
                r.LinkedDefects
                    .Select(d => new LinkedDefectResponse(d.Id, d.Title, d.Status.ToString()))
                    .ToList()));

            return Results.Ok(rows);
        });

        group.MapGet("/metrics", async (
            Guid? suiteId,
            ITestSuiteRepository suites,
            IResultRepository results,
            IRequirementRepository requirements) =>
        {
            var trees = await LoadTreesAsync(suiteId, suites);
            if (trees is null)
                return Results.NotFound();

            var allResults = await results.GetAllWithDetailsAsync();
            var allRequirements = await requirements.GetAllAsync();

            var visitor = new MetricsVisitor(allResults, allRequirements);
            foreach (var tree in trees)
                tree.Accept(visitor);

            var metrics = visitor.GetMetrics();
            return Results.Ok(new MetricsResponse(
                Math.Round(metrics.CoveragePercent, 1),
                Math.Round(metrics.DefectDensity, 2)));
        });
    }

    // suiteId задано: звіт по одній гілці. Не задано: по всіх кореневих сьютах
    private static async Task<List<ITestComponent>?> LoadTreesAsync(
        Guid? suiteId, ITestSuiteRepository suites)
    {
        if (suiteId is Guid id)
        {
            try
            {
                return new List<ITestComponent> { await suites.GetTreeAsync(id) };
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        var roots = (await suites.GetAllAsync()).Where(s => s.ParentSuiteId == null);

        var trees = new List<ITestComponent>();
        foreach (var root in roots)
            trees.Add(await suites.GetTreeAsync(root.Id));

        return trees;
    }
}