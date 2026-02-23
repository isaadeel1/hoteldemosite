using System.Net.Http.Headers;

namespace HotelBookingSystem.Core.Infrastructure;

/// <summary>
/// Adds the current user's JWT from cookie auth to outgoing API requests.
/// </summary>
public class JwtBearerHandler : DelegatingHandler
{
    public const string AccessTokenClaimType = "access_token";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public JwtBearerHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _httpContextAccessor.HttpContext?.User?.FindFirst(AccessTokenClaimType)?.Value;
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await base.SendAsync(request, cancellationToken);
    }
}
