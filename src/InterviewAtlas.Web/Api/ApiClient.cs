using System.Net;
using System.Net.Http.Json;
using InterviewAtlas.Application.Clients;
using InterviewAtlas.Application.ClientUnits;
using InterviewAtlas.Application.Common;
using InterviewAtlas.Application.InterviewLogs;

namespace InterviewAtlas.Web.Api;

public sealed class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // Auth
    public async Task<bool> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        // Identity minimal API expects form-url-encoded: email & password
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = email,
            ["password"] = password
        });

        var resp = await _http.PostAsync("/login?useCookies=true", content, ct);
        return resp.IsSuccessStatusCode;
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        // identity endpoint
        await _http.PostAsync("/logout", content: null, ct);
    }

    // Clients
    public Task<IReadOnlyList<ClientListItemDto>?> GetClientsAsync(CancellationToken ct = default)
        => _http.GetFromJsonAsync<IReadOnlyList<ClientListItemDto>>("/api/clients", ct);

    public Task<ClientDetailDto?> GetClientAsync(Guid id, CancellationToken ct = default)
        => _http.GetFromJsonAsync<ClientDetailDto>($"/api/clients/{id}", ct);

    public async Task<Guid?> CreateClientAsync(CreateClientRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("/api/clients", request, ct);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(cancellationToken: ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public async Task<bool> UpdateClientAsync(Guid id, UpdateClientRequest request, CancellationToken ct = default)
        => (await _http.PutAsJsonAsync($"/api/clients/{id}", request, ct)).IsSuccessStatusCode;

    // Units
    public Task<IReadOnlyList<ClientUnitListItemDto>?> GetUnitsAsync(Guid clientId, CancellationToken ct = default)
        => _http.GetFromJsonAsync<IReadOnlyList<ClientUnitListItemDto>>($"/api/clients/{clientId}/units", ct);

    public Task<ClientUnitListItemDto?> GetUnitAsync(Guid id, CancellationToken ct = default)
        => _http.GetFromJsonAsync<ClientUnitListItemDto>($"/api/units/{id}", ct);

    public async Task<Guid?> CreateUnitAsync(Guid clientId, CreateClientUnitRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync($"/api/clients/{clientId}/units", request, ct);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(cancellationToken: ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public async Task<bool> UpdateUnitAsync(Guid id, UpdateClientUnitRequest request, CancellationToken ct = default)
        => (await _http.PutAsJsonAsync($"/api/units/{id}", request, ct)).IsSuccessStatusCode;

    // Interview Logs
    public async Task<Guid?> CreateInterviewLogAsync(CreateInterviewLogRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("/api/interview-logs", request, ct);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(cancellationToken: ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public Task<InterviewLogDetailDto?> GetInterviewLogAsync(Guid id, CancellationToken ct = default)
        => _http.GetFromJsonAsync<InterviewLogDetailDto>($"/api/interview-logs/{id}", ct);

    public async Task<PagedResult<InterviewLogSearchItemDto>?> SearchInterviewLogsAsync(InterviewLogSearchRequest request, CancellationToken ct = default)
    {
        var url = "/api/interview-logs/search" + QueryString.Create(new Dictionary<string, string?>
        {
            ["ClientId"] = request.ClientId?.ToString(),
            ["ClientUnitId"] = request.ClientUnitId?.ToString(),
            ["Category"] = request.Category?.ToString(),
            ["CandidateLevel"] = request.CandidateLevel?.ToString(),
            ["Outcome"] = request.Outcome?.ToString(),
            ["From"] = request.From?.ToString("O"),
            ["To"] = request.To?.ToString("O"),
            ["Keyword"] = request.Keyword,
            ["Page"] = request.Page.ToString(),
            ["PageSize"] = request.PageSize.ToString()
        }).ToUriComponent();

        return await _http.GetFromJsonAsync<PagedResult<InterviewLogSearchItemDto>>(url, ct);
    }

    public async Task<bool> UpdateInterviewLogAsync(Guid id, UpdateInterviewLogRequest request, CancellationToken ct = default)
        => (await _http.PutAsJsonAsync($"/api/interview-logs/{id}", request, ct)).IsSuccessStatusCode;

    public async Task<bool> DeleteInterviewLogAsync(Guid id, CancellationToken ct = default)
        => (await _http.DeleteAsync($"/api/interview-logs/{id}", ct)).IsSuccessStatusCode;
}
