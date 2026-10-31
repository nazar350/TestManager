using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TestManager.App.Models;

namespace TestManager.App.Services;

public class ApiClient
{
    // Слеш наприкінці адреси обов'язковий для відносних шляхів
    private readonly HttpClient http = new() { BaseAddress = new Uri("http://localhost:5091/") };

    public async Task<List<RequirementResponse>> GetRequirementsAsync() =>
        await http.GetFromJsonAsync<List<RequirementResponse>>("api/requirements")
        ?? new List<RequirementResponse>();

    public async Task<RequirementResponse?> CreateRequirementAsync(string title, string description)
    {
        var response = await http.PostAsJsonAsync(
            "api/requirements", new CreateRequirementRequest(title, description));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RequirementResponse>();
    }
}