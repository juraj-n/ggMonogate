using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;

namespace MonogateApp.Web.Services;

public class AuthorizationHeaderHandler(CurrentUserService currentUser, NavigationManager navigation)
    : DelegatingHandler
{
    private const string BearerScheme = "Bearer";
    private const string LoginPath = "/login";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? token = currentUser.Token;

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue(BearerScheme, token);
        }

        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

        if (token is not null && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await currentUser.SignOutAsync();
            navigation.NavigateTo(LoginPath);
        }

        return response;
    }
}