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
}