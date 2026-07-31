using System.Security.Claims;
using System.Text.Encodings.Web;
using LuftBorn.IdentityProvider.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace LuftBorn.IdentityProvider.Controllers;

public class AccountController : Controller
{
    private readonly DemoUserStore _userStore;

    public AccountController(DemoUserStore userStore)
    {
        _userStore = userStore;
    }

    [HttpGet("~/account/login")]
    public IActionResult Login(string? returnUrl = null, string? error = null)
    {
        return Content(BuildLoginPage(returnUrl, error), "text/html");
    }

    [HttpPost("~/account/login")]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var user = _userStore.FindByCredentials(username, password);
        if (user is null)
        {
            return Content(BuildLoginPage(returnUrl, "Invalid username or password."), "text/html");
        }

        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        identity.AddClaim(new Claim(Claims.Subject, user.Subject));
        identity.AddClaim(new Claim(Claims.Name, user.DisplayName));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Redirect(GetSafeReturnUrl(returnUrl));
    }

    private string GetSafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";

    private static string BuildLoginPage(string? returnUrl, string? error)
    {
        var encodedReturnUrl = HtmlEncoder.Default.Encode(returnUrl ?? string.Empty);
        var errorBlock = string.IsNullOrEmpty(error)
            ? string.Empty
            : $"<p class=\"error\">{HtmlEncoder.Default.Encode(error)}</p>";

        return $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>LuftBorn Identity Provider — Sign in</title>
          <style>
            body { font-family: 'Segoe UI', system-ui, sans-serif; background: #0f172a; color: #e2e8f0;
                   display: flex; align-items: center; justify-content: center; height: 100vh; margin: 0; }
            .card { background: #1e293b; border: 1px solid #334155; border-radius: 16px; padding: 32px;
                    width: 320px; box-shadow: 0 20px 45px rgba(0,0,0,0.35); }
            h1 { font-size: 1.25rem; margin: 0 0 4px; }
            p.sub { color: #94a3b8; margin: 0 0 20px; font-size: 0.9rem; }
            label { display: block; font-size: 0.85rem; color: #94a3b8; margin-bottom: 4px; }
            input { width: 100%; padding: 10px 12px; margin-bottom: 16px; background: #273449;
                    border: 1px solid #334155; border-radius: 6px; color: #e2e8f0; box-sizing: border-box; }
            button { width: 100%; padding: 10px; background: #6366f1; color: #fff; border: none;
                     border-radius: 6px; font-weight: 600; cursor: pointer; }
            button:hover { background: #4f46e5; }
            .error { color: #f87171; font-size: 0.85rem; margin-bottom: 12px; }
            .hint { margin-top: 16px; font-size: 0.8rem; color: #64748b; text-align: center; }
          </style>
        </head>
        <body>
          <form class="card" method="post" action="/account/login">
            <h1>Sign in</h1>
            <p class="sub">LuftBorn Identity Provider</p>
            {{errorBlock}}
            <input type="hidden" name="returnUrl" value="{{encodedReturnUrl}}" />
            <label for="username">Username</label>
            <input id="username" name="username" autocomplete="username" autofocus />
            <label for="password">Password</label>
            <input id="password" name="password" type="password" autocomplete="current-password" />
            <button type="submit">Sign in</button>
            <p class="hint">Demo credentials: demo / Password123!</p>
          </form>
        </body>
        </html>
        """;
    }
}
