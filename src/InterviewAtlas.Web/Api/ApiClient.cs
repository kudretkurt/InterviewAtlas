using System.Net;
using InterviewAtlas.Application.Clients;
using InterviewAtlas.Application.ClientUnits;
using InterviewAtlas.Application.Common;
using InterviewAtlas.Application.InterviewLogs;

namespace InterviewAtlas.Web.Api;

public sealed class ApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(HttpClient http, ILogger<ApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    private static void ThrowIfUnauthorized(HttpResponseMessage resp)
    {
        if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new UnauthorizedException();
    }

    private async Task<T?> GetJsonOrUnauthorizedAsync<T>(string requestUri, CancellationToken ct)
    {
        using var resp = await _http.GetAsync(requestUri, ct);
        ThrowIfUnauthorized(resp);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<T>(ct);
    }

    // Auth
    public async Task<bool> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        _logger.LogInformation("Login attempt for {Email}", email);

        var resp = await _http.PostAsJsonAsync("/login?useCookies=true", new
        {
            email,
            password
        }, ct);

        _logger.LogInformation("Login response: {StatusCode}", resp.StatusCode);
        return resp.IsSuccessStatusCode;
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        // identity endpoint
        await _http.PostAsync("/logout", null, ct);
    }

    // Clients
    public Task<IReadOnlyList<ClientListItemDto>?> GetClientsAsync(CancellationToken ct = default)
    {
        return GetJsonOrUnauthorizedAsync<IReadOnlyList<ClientListItemDto>>("/api/clients", ct);
    }

    public Task<ClientDetailDto?> GetClientAsync(Guid id, CancellationToken ct = default)
    {
        return GetJsonOrUnauthorizedAsync<ClientDetailDto>($"/api/clients/{id}", ct);
    }

    public async Task<Guid?> CreateClientAsync(CreateClientRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("/api/clients", request, ct);
        ThrowIfUnauthorized(resp);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public async Task<bool> UpdateClientAsync(Guid id, UpdateClientRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PutAsJsonAsync($"/api/clients/{id}", request, ct);
        ThrowIfUnauthorized(resp);
        return resp.IsSuccessStatusCode;
    }

    // Units
    public Task<IReadOnlyList<ClientUnitListItemDto>?> GetUnitsAsync(Guid clientId, CancellationToken ct = default)
    {
        return GetJsonOrUnauthorizedAsync<IReadOnlyList<ClientUnitListItemDto>>($"/api/clients/{clientId}/units", ct);
    }

    public Task<ClientUnitListItemDto?> GetUnitAsync(Guid id, CancellationToken ct = default)
    {
        return GetJsonOrUnauthorizedAsync<ClientUnitListItemDto>($"/api/units/{id}", ct);
    }

    public async Task<Guid?> CreateUnitAsync(Guid clientId, CreateClientUnitRequest request,
        CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync($"/api/clients/{clientId}/units", request, ct);
        ThrowIfUnauthorized(resp);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public async Task<bool> UpdateUnitAsync(Guid id, UpdateClientUnitRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PutAsJsonAsync($"/api/units/{id}", request, ct);
        ThrowIfUnauthorized(resp);
        return resp.IsSuccessStatusCode;
    }

    // Interview Logs
    public async Task<Guid?> CreateInterviewLogAsync(CreateInterviewLogRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("/api/interview-logs", request, ct);
        ThrowIfUnauthorized(resp);
        if (!resp.IsSuccessStatusCode) return null;

        var doc = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>(ct);
        return doc != null && doc.TryGetValue("id", out var idStr) && Guid.TryParse(idStr, out var id) ? id : null;
    }

    public Task<InterviewLogDetailDto?> GetInterviewLogAsync(Guid id, CancellationToken ct = default)
    {
        return GetJsonOrUnauthorizedAsync<InterviewLogDetailDto>($"/api/interview-logs/{id}", ct);
    }

    public async Task<PagedResult<InterviewLogSearchItemDto>?> SearchInterviewLogsAsync(
        InterviewLogSearchRequest request, CancellationToken ct = default)
    {
        // Only include query params that actually have values.
        var qs = new Dictionary<string, string?>
        {
            ["ClientId"] = request.ClientId?.ToString(),
            ["ClientUnitId"] = request.ClientUnitId?.ToString(),
            ["Category"] = request.Category?.ToString(),
            ["CandidateLevel"] = request.CandidateLevel?.ToString(),
            ["Outcome"] = request.Outcome?.ToString(),
            ["From"] = request.From?.ToString("yyyy-MM-dd"),
            ["To"] = request.To?.ToString("yyyy-MM-dd"),
            ["Keyword"] = request.Keyword,
            ["Page"] = request.Page.ToString(),
            ["PageSize"] = request.PageSize.ToString()
        };

        var url = "/api/interview-logs/search" +
                  QueryString.Create(qs.Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))).ToUriComponent();

        return await GetJsonOrUnauthorizedAsync<PagedResult<InterviewLogSearchItemDto>>(url, ct);
    }

    public async Task<bool> UpdateInterviewLogAsync(Guid id, UpdateInterviewLogRequest request,
        CancellationToken ct = default)
    {
        var resp = await _http.PutAsJsonAsync($"/api/interview-logs/{id}", request, ct);
        ThrowIfUnauthorized(resp);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteInterviewLogAsync(Guid id, CancellationToken ct = default)
    {
        var resp = await _http.DeleteAsync($"/api/interview-logs/{id}", ct);
        ThrowIfUnauthorized(resp);
        return resp.IsSuccessStatusCode;
    }
}