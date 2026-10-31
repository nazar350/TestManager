using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.Builder;
using TestManager.Domain.Patterns.Command;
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

        app.MapGet("/api/defects", async (string? status, IDefectRepository defects) =>
        {
            var all = await defects.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<DefectStatus>(status, ignoreCase: true, out var filter)
                    || !Enum.IsDefined(filter))
                    return Results.BadRequest("Status must be: New, InProgress, Fixed or Verified");

                all = all.Where(d => d.Status == filter).ToList();
            }

            return Results.Ok(all.Select(ToSummary));
        });

        app.MapPatch("/api/defects/{id:guid}/status", async (
            Guid id,
            SetDefectStatusRequest request,
            IDefectRepository defects,
            CommandHistory history) =>
        {
            var defect = await defects.GetByIdAsync(id);
            if (defect is null)
                return Results.NotFound();

            Action<Defect>? transition = request.Action?.Trim().ToLowerInvariant() switch
            {
                "inprogress" => d => d.MarkInProgress(),
                "fixed" => d => d.MarkFixed(),
                "verified" => d => d.Verify(),
                "reopen" => d => d.Reopen(),
                _ => null
            };

            if (transition is null)
                return Results.BadRequest("Action must be: InProgress, Fixed, Verified or Reopen");

            try
            {
                history.ExecuteCommand(new ChangeDefectStatusCommand(defect, transition));
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(ex.Message);   // State не дозволив цей перехід
            }

            await defects.SaveChangesAsync();
            return Results.Ok(ToSummary(defect));
        });

        app.MapPatch("/api/defects/{id:guid}/assign", async (
            Guid id,
            AssignDeveloperRequest request,
            IDefectRepository defects,
            IUserRepository users) =>
        {
            var defect = await defects.GetByIdAsync(id);
            if (defect is null)
                return Results.NotFound();

            var developer = await users.GetByIdAsync(request.DeveloperId);
            if (developer is null)
                return Results.BadRequest($"User {request.DeveloperId} not found");

            if (defect.Status == DefectStatus.Verified)
                return Results.Conflict("Cannot assign a developer to a verified defect");

            if (developer.Role != UserRole.Developer)
                return Results.BadRequest("Only a user with the Developer role can be assigned");

            defect.AssignDeveloper(developer.Id);
            await defects.SaveChangesAsync();

            return Results.Ok(ToSummary(defect));
        });
    }

    private static DefectResponse ToResponse(Defect d) => new(
        d.Id, d.Title, d.Description, d.Severity.ToString(), d.Status.ToString(),
        d.ResultId, d.ReportedByUserId, d.AssignedDeveloperId,
        d.Attachments
            .Select(a => new AttachmentResponse(a.Id, a.Type.ToString(), a.Data))
            .ToList());

    private static DefectSummaryResponse ToSummary(Defect d) => new(
        d.Id, d.Title, d.Severity.ToString(), d.Status.ToString(),
        d.ResultId, d.AssignedDeveloperId);
}