using System.Net;

namespace InterviewAtlas.Web.Api;

/// <summary>
///     Ensures auth cookies set by the API are stored and sent on subsequent requests.
///     For server-side Blazor, a single HttpClient instance with a CookieContainer is enough.
/// </summary>
public sealed class CookieDelegatingHandler : DelegatingHandler
{
    public CookieDelegatingHandler()
    {
        InnerHandler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = new CookieContainer(),
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };
    }
}