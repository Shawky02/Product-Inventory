namespace LuftBorn.IdentityProvider;

public static class AuthConfiguration
{
    public const string SpaClientId = "luftborn-spa";

    public const string ApiScope = "products.access";

    public const string ApiResource = "luftborn-api";

    public const string SpaRedirectUri = "http://localhost:5173/callback";

    public const string SpaPostLogoutRedirectUri = "http://localhost:5173/";
}
