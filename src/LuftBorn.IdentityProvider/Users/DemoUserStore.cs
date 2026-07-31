namespace LuftBorn.IdentityProvider.Users;

// Demo-only in-memory user store. A real deployment would replace this with a
// proper identity source (Active Directory, ASP.NET Core Identity, etc.).
public class DemoUserStore
{
    private readonly IReadOnlyList<DemoUser> _users =
    [
        new DemoUser(
            Subject: "a1b2c3d4-0000-0000-0000-000000000001",
            Username: "demo",
            Password: "Password123!",
            DisplayName: "Demo User",
            Email: "demo@luftborn.local"),
    ];

    public DemoUser? FindByCredentials(string username, string password) =>
        _users.FirstOrDefault(user =>
            string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase)
            && user.Password == password);

    public DemoUser? FindBySubject(string subject) =>
        _users.FirstOrDefault(user => user.Subject == subject);
}
