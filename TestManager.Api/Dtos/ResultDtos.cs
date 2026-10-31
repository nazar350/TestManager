namespace TestManager.Api.Dtos
{
    public record SetResultStatusRequest(string Status);
    public record ResultStatusResponse(Guid Id, string Status, DateTime ExecutedAt);
}
