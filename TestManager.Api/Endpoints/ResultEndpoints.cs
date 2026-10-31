using TestManager.Api.Dtos;
using TestManager.Data.Repositories;
using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.Command;
// + using на namespace-и ResultStatus, SetResultCommand, CommandHistory

namespace TestManager.Api.Endpoints;

public static class ResultEndpoints
{
    public static void MapResultEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/api/results/{id:guid}/status", async (
            Guid id,
            SetResultStatusRequest request,
            IResultRepository results,
            CommandHistory history) =>
        {
            var result = await results.GetByIdAsync(id);
            if (result is null)
                return Results.NotFound();

            if (!Enum.TryParse<ResultStatus>(request.Status, ignoreCase: true, out var status)
                || !Enum.IsDefined(status))
                return Results.BadRequest("Status must be: Untested, Passed, Failed or Blocked");

            history.ExecuteCommand(new SetResultCommand(result, status));
            await results.SaveChangesAsync();

            return Results.Ok(new ResultStatusResponse(
                result.Id, result.Status.ToString(), result.ExecutedAt));
        });

        app.MapPost("/api/history/undo", async (
        CommandHistory history,
        IResultRepository results,
        IDefectRepository defects) =>
        {
            var undone = history.UndoLast();
            if (undone is null)
                return Results.NotFound("Nothing to undo");

            if (undone is SetResultCommand setResult)
            {
                results.Update(setResult.Target);
                await results.SaveChangesAsync();
            }
            else if (undone is ChangeDefectStatusCommand changeDefect)
            {
                defects.Update(changeDefect.Target);
                await defects.SaveChangesAsync();
            }

            return Results.Ok(new { undone = undone.GetType().Name });
        });
    }
}