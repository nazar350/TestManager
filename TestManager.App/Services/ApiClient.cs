using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TestManager.App.Models;

namespace TestManager.App.Services;

public class ApiClient
{
    private readonly HttpClient http = new() { BaseAddress = new Uri("http://localhost:5091/") };

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var body = (await response.Content.ReadAsStringAsync()).Trim('"');
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(body) ? response.ReasonPhrase : body,
            null,
            response.StatusCode);
    }

    // Вимоги
    public async Task<List<RequirementResponse>> GetRequirementsAsync() =>
        await http.GetFromJsonAsync<List<RequirementResponse>>("api/requirements")
        ?? new List<RequirementResponse>();

    public async Task<RequirementResponse?> CreateRequirementAsync(string title, string description)
    {
        var response = await http.PostAsJsonAsync(
            "api/requirements", new CreateRequirementRequest(title, description));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<RequirementResponse>();
    }

    public async Task<List<SuiteResponse>> GetSuitesAsync() =>
        await http.GetFromJsonAsync<List<SuiteResponse>>("api/suites")
        ?? new List<SuiteResponse>();

    public async Task<TreeNodeResponse?> GetTreeAsync(Guid suiteId) =>
        await http.GetFromJsonAsync<TreeNodeResponse>($"api/suites/{suiteId}/tree");

    public async Task<SuiteResponse?> CreateSuiteAsync(string name, string description, Guid? parentId)
    {
        var response = await http.PostAsJsonAsync(
            "api/suites", new CreateSuiteRequest(name, description, parentId));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<SuiteResponse>();
    }

    public async Task<CaseResponse?> CreateCaseAsync(CreateCaseRequest request)
    {
        var response = await http.PostAsJsonAsync("api/cases", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<CaseResponse>();
    }

    public async Task<CaseResponse?> GetCaseAsync(Guid id) =>
    await http.GetFromJsonAsync<CaseResponse>($"api/cases/{id}");

    public async Task<List<TraceabilityRowResponse>> GetTraceabilityAsync() =>
        await http.GetFromJsonAsync<List<TraceabilityRowResponse>>("api/reports/traceability")
        ?? new List<TraceabilityRowResponse>();

    // Прогони й результати
    public async Task<List<RunResponse>> GetRunsAsync() =>
        await http.GetFromJsonAsync<List<RunResponse>>("api/runs")
        ?? new List<RunResponse>();

    public async Task<RunResponse?> CreateRunAsync(CreateRunRequest request)
    {
        var response = await http.PostAsJsonAsync("api/runs", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<RunResponse>();
    }

    public async Task<List<ResultResponse>> GetRunResultsAsync(Guid runId) =>
        await http.GetFromJsonAsync<List<ResultResponse>>($"api/runs/{runId}/results")
        ?? new List<ResultResponse>();

    public async Task SetResultStatusAsync(Guid resultId, string status)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/results/{resultId}/status")
        {
            Content = JsonContent.Create(new SetResultStatusRequest(status))
        };
        var response = await http.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task<string> UndoAsync()
    {
        var response = await http.PostAsync("api/history/undo", null);
        await EnsureSuccessAsync(response);
        var body = await response.Content.ReadFromJsonAsync<UndoResponse>();
        return body?.Undone ?? string.Empty;
    }

    public async Task<DefectResponse?> CreateDefectAsync(Guid resultId, CreateDefectRequest request)
    {
        var response = await http.PostAsJsonAsync($"api/results/{resultId}/defects", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<DefectResponse>();
    }

    public async Task DeleteRequirementAsync(Guid id) => await DeleteAsync($"api/requirements/{id}");
    public async Task DeleteSuiteAsync(Guid id) => await DeleteAsync($"api/suites/{id}");
    public async Task DeleteCaseAsync(Guid id) => await DeleteAsync($"api/cases/{id}");

    private async Task DeleteAsync(string url)
    {
        var response = await http.DeleteAsync(url);
        await EnsureSuccessAsync(response);
    }

    // Дефекти й користувачі
    public async Task<List<DefectSummaryResponse>> GetDefectsAsync(string? status = null)
    {
        var url = string.IsNullOrWhiteSpace(status) ? "api/defects" : $"api/defects?status={status}";
        return await http.GetFromJsonAsync<List<DefectSummaryResponse>>(url)
               ?? new List<DefectSummaryResponse>();
    }

    public async Task<DefectResponse?> GetDefectAsync(Guid id) =>
        await http.GetFromJsonAsync<DefectResponse>($"api/defects/{id}");

    public async Task SetDefectStatusAsync(Guid id, string action)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/defects/{id}/status")
        {
            Content = JsonContent.Create(new SetDefectStatusRequest(action))
        };
        var response = await http.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task AssignDeveloperAsync(Guid defectId, Guid developerId)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, $"api/defects/{defectId}/assign")
        {
            Content = JsonContent.Create(new AssignDeveloperRequest(developerId))
        };
        var response = await http.SendAsync(request);
        await EnsureSuccessAsync(response);
    }

    public async Task<List<UserResponse>> GetUsersAsync(string? role = null)
    {
        var url = string.IsNullOrWhiteSpace(role) ? "api/users" : $"api/users?role={role}";
        return await http.GetFromJsonAsync<List<UserResponse>>(url) ?? new List<UserResponse>();
    }

    public async Task<MetricsResponse?> GetMetricsAsync() =>
    await http.GetFromJsonAsync<MetricsResponse>("api/reports/metrics");

    public async Task<UserResponse?> CreateUserAsync(string name, string role)
    {
        var response = await http.PostAsJsonAsync("api/users", new CreateUserRequest(name, role));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<UserResponse>();
    }

    public async Task UpdateRequirementAsync(Guid id, string title, string description)
    {
        var response = await http.PutAsJsonAsync(
            $"api/requirements/{id}", new UpdateRequirementRequest(title, description));
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateSuiteAsync(Guid id, string name, string description)
    {
        var response = await http.PutAsJsonAsync(
            $"api/suites/{id}", new UpdateSuiteRequest(name, description));
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateCaseAsync(Guid id, UpdateCaseRequest request)
    {
        var response = await http.PutAsJsonAsync($"api/cases/{id}", request);
        await EnsureSuccessAsync(response);
    }
}