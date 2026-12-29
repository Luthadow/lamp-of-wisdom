using LampOfWisdom.Backend.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace LampOfWisdom.Backend.Data;

public sealed class LampDbContextFactory : IDesignTimeDbContextFactory<LampDbContext>
{
    public LampDbContext CreateDbContext(string[] args)
    {
        var databaseUrl = Environment.GetEnvironmentVariable("STAGING_TEST_DATABASE_URL")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        var optionsBuilder = new DbContextOptionsBuilder<LampDbContext>();
        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            optionsBuilder.UseNpgsql(new NpgsqlConnection());
        }
        else
        {
            optionsBuilder.UseNpgsql(DatabaseConnectionString.FromEnvironment(databaseUrl));
        }

        return new LampDbContext(optionsBuilder.Options);
    }
}
