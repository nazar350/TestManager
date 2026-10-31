using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.Builder;
// + using: TestManager.Domain.Entities і namespace Builder-а (Ctrl+. підкаже)

namespace TestManager.Api.Endpoints;

public static class DefectEndpoints
{
    public static void MapDefectEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/results/{resultId:guid}/defects", async (
            Guid resultId,
            CreateDefectRequest request,
            IResultRepository results,
            IUserRepository users) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest("Title is required");

            if (!Enum.TryParse<Severity>(request.Severity, ignoreCase: true, out var severity)
                || !Enum.IsDefined(severity))
                return Results.BadRequest("Severity must be: Low, Medium, High or Critical");

            var result = await results.GetByIdAsync(resultId);
            if (result is null)
                return Results.NotFound();

            if (request.ReportedByUserId is Guid reporterId
                && await users.GetByIdAsync(reporterId) is null)
                return Results.BadRequest($"User {reporterId} not found");

            // Builder: збираємо дефект покроково, необов'язкові частини додаємо за потреби
            IBugReportBuilder builder = new BugReportBuilder()
                .SetTitle(request.Title)
                .SetDescription(request.Description ?? string.Empty)
                .SetSeverity(severity);

            if (request.ReportedByUserId is Guid reporter)
                builder.SetReportedBy(reporter);

            foreach (var path in request.ScreenshotPaths ?? new List<string>())
                builder.AttachScreenshot(path);

            foreach (var path in request.LogPaths ?? new List<string>())
                builder.AttachLog(path);

            if (!string.IsNullOrWhiteSpace(request.Coordinates))
                builder.SetCoordinates(request.Coordinates);

            var defect = builder.GetResult();

            result.AddDefect(defect);
            if (result.GetStatus() != ResultStatus.Failed)
                result.SetStatus(ResultStatus.Failed);   // дефект означає, що кейс провалено

            await results.SaveChangesAsync();

            return Results.Created($"/api/defects/{defect.Id}", ToResponse(defect));
        });

        app.MapGet("/api/defects/{id:guid}", async (Guid id, IDefectRepository defects) =>
        {
            var defect = await defects.GetByIdAsync(id);
            return defect is null ? Results.NotFound() : Results.Ok(ToResponse(defect));
        });
    }

    private static DefectResponse ToResponse(Defect d) => new(
        d.Id, d.Title, d.Description, d.Severity.ToString(), d.Status.ToString(),
        d.ResultId, d.ReportedByUserId, d.AssignedDeveloperId,
        d.Attachments
            .Select(a => new AttachmentResponse(a.Id, a.Type.ToString(), a.Data))
            .ToList());
}