using System.Collections.Immutable;
using System.Security.Claims;
using LuftBorn.IdentityProvider.Users;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace LuftBorn.IdentityProvider.Controllers;

public class AuthorizationController : Controller
{
    private readonly DemoUserStore _userStore;

    public AuthorizationController(DemoUserStore userStore)
    {
        _userStore = userStore;
    }

    [HttpGet("~/connect/authorize")]
    [HttpPost("~/connect/authorize")]
    public async Task<IActionResult> Authorize()
    {
        var request = GetOpenIddictRequest();

        var authenticationResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!authenticationResult.Succeeded)
        {
            return Challenge(
                new AuthenticationProperties { RedirectUri = BuildCurrentUrl() },
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

        var subject = authenticationResult.Principal.GetClaim(Claims.Subject);
        var user = subject is null ? null : _userStore.FindBySubject(subject);
        if (user is null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Challenge(
                new AuthenticationProperties { RedirectUri = BuildCurrentUrl() },
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

        var principal = CreatePrincipal(user, request.GetScopes());
        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpPost("~/connect/token")]
    public async Task<IActionResult> Exchange()
    {
        var request = GetOpenIddictRequest();

        if (!request.IsAuthorizationCodeGrantType() && !request.IsRefreshTokenGrantType())
        {
            throw new InvalidOperationException("The specified grant type is not supported.");
        }

        var authenticationResult = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        var principal = authenticationResult.Principal
            ?? throw new InvalidOperationException("The authorization grant could not be resolved.");

        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpGet("~/connect/logout")]
    [HttpPost("~/connect/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return SignOut(
            new AuthenticationProperties { RedirectUri = "/" },
            OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpGet("~/connect/userinfo")]
    public IActionResult UserInfo()
    {
        var subject = User.GetClaim(Claims.Subject);
        var user = subject is null ? null : _userStore.FindBySubject(subject);
        if (user is null)
        {
            return Challenge(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        return Ok(new Dictionary<string, object>
        {
            [Claims.Subject] = user.Subject,
            [Claims.Name] = user.DisplayName,
            [Claims.Email] = user.Email,
        });
    }

    private ClaimsPrincipal CreatePrincipal(DemoUser user, ImmutableArray<string> requestedScopes)
    {
        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        identity.SetClaim(Claims.Subject, user.Subject);
        identity.SetClaim(Claims.Name, user.DisplayName);
        identity.SetClaim(Claims.Email, user.Email);

        var principal = new ClaimsPrincipal(identity);
        principal.SetScopes(requestedScopes);
        principal.SetResources(AuthConfiguration.ApiResource);
        principal.SetDestinations(claim => ResolveDestinations(claim, requestedScopes));

        return principal;
    }

    private static IEnumerable<string> ResolveDestinations(Claim claim, ImmutableArray<string> scopes)
    {
        switch (claim.Type)
        {
            case Claims.Name:
                yield return Destinations.AccessToken;
                if (scopes.Contains(Scopes.Profile))
                {
                    yield return Destinations.IdentityToken;
                }
                yield break;

            case Claims.Email:
                yield return Destinations.AccessToken;
                if (scopes.Contains(Scopes.Email))
                {
                    yield return Destinations.IdentityToken;
                }
                yield break;

            default:
                yield return Destinations.AccessToken;
                yield break;
        }
    }

    private OpenIddictRequest GetOpenIddictRequest() =>
        HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request could not be retrieved.");

    private string BuildCurrentUrl() =>
        Request.PathBase + Request.Path + QueryString.Create(
            Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList());
}
