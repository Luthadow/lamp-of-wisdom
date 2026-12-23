using LampOfWisdom.Backend.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LampOfWisdom.Backend.Data;

public sealed class LampDbContextFactory : IDesignTimeDbContextFactory<LampDbContext>
{
    public LampDbContext CreateDbContext(string[] args)
    {
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            throw new InvalidOperationException("Set DATABASE_URL or ConnectionStrings__DefaultConnection before running EF Core tooling.");
        }

        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseNpgsql(DatabaseConnectionString.FromEnvironment(databaseUrl))
            .Options;

        return new LampDbContext(options);
    }
}
