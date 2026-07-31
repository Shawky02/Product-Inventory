using Microsoft.EntityFrameworkCore;

namespace LuftBorn.IdentityProvider.Data;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }
}
