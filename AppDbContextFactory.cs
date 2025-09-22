using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace react_taskapp.Server.Data
{
    /*
    Plan (pseudocode):
    - Implement IDesignTimeDbContextFactory<AppDbContext> to allow EF Tools to create the DbContext without the app host.
    - Build configuration from:
        - appsettings.json (optional)
        - appsettings.{ENV}.json (optional)
        - environment variables
    - Resolve connection string from:
        - "DefaultConnection" or "AppDbConnection"
        - fallback to a localdb SQL Server connection if none are found
    - Auto-detect provider:
        - If connection string looks like Sqlite (Filename= or Data Source= without Server=) => UseSqlite
        - Else => UseSqlServer
    - Return new AppDbContext with constructed options
    */

    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var connectionString =
                configuration.GetConnectionString("DefaultConnection") ??
                configuration.GetConnectionString("AppDbConnection") ??
                "Server=(localdb)\\mssqllocaldb;Database=react_taskapp;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            var connLower = connectionString?.ToLowerInvariant() ?? string.Empty;
            if (connLower.Contains("filename=") || (connLower.Contains("data source=") && !connLower.Contains("server=")))
            {
                optionsBuilder.UseSqlite(connectionString);
            }
            else
            {
                optionsBuilder.UseSqlServer(connectionString);
            }

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
