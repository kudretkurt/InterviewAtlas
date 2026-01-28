namespace InterviewAtlas.Web.Api;

/// <summary>
///     Very small auth state helper for the Web UI.
///     We don't wire full Blazor authentication state yet; instead we probe the API (cookie-based auth).
/// </summary>
public sealed class AuthState
{
    public bool IsAuthenticated { get; private set; }
    public event Action? StateChanged;

    /// <summary>
    ///     Checks if the current request has a valid auth cookie by probing an auth-protected API endpoint.
    /// </summary>
    public async Task<bool> RefreshAsync(ApiClient api, CancellationToken ct = default)
    {
        var previous = IsAuthenticated;

        try
        {
            // Any endpoint that requires auth works.
            await api.GetClientsAsync(ct);
            IsAuthenticated = true;
        }
        catch (UnauthorizedException)
        {
            IsAuthenticated = false;
        }

        if (previous != IsAuthenticated)
            StateChanged?.Invoke();

        return IsAuthenticated;
    }

    public void MarkAuthenticated()
    {
        if (IsAuthenticated)
            return;

        IsAuthenticated = true;
        StateChanged?.Invoke();
    }

    public void MarkLoggedOut()
    {
        if (!IsAuthenticated)
            return;

        IsAuthenticated = false;
        StateChanged?.Invoke();
    }
}