using EnityFrameworkCore.Data.Configurations;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EnityFrameworkCore.Data;

// used for a Console Project before
public class FootballLeagueDbContext : DbContext
{
    // Environment is a built-in .NET class that gives you information
    // about the system (OS)
    //public FootballLeagueDbContext()
    //{
    //    // Gets a special system folder (LocalApplicationData)
    //    // This is a standard OS location for app-specific data
    //    var folder = Environment.SpecialFolder.LocalApplicationData;

    //    // Converts that special folder into a real file system path
    //    // Example (Windows): C:\Users\YourUser\AppData\Local
    //    var path = Environment.GetFolderPath(folder);

    //    // Combines the folder path with the database file name
    //    // Result: C:\Users\YourUser\AppData\Local\FootballLeague_EFCore.db
    //    DbPath = Path.Combine(path, "FootballLeague_EFCore.db");
    //}

    // Constructor for FootballLeagueDbContext
    // This constructor is called automatically by Dependency Injection (DI)

    // Used for API Project that has IOC Container
    public FootballLeagueDbContext(
        DbContextOptions<FootballLeagueDbContext> options) : base(options)
    {
        // Pass the configuration options to the DbContext base class
        // These options contain information such as:
        // - Which database provider to use (SQL Server, SQLite, etc.)
        // - Connection string
        // - EF Core configuration settings

        // Example:
        // options might contain:
        // "UseSqlServer(connectionString)"

        // No additional code is needed here because
        // the base DbContext class handles the setup.
    }

    // Team = record (Entity)
    // Teams = Table
    public DbSet<Team> Teams { get; set; }
    public DbSet<Coach> Coaches { get; set; }
    public DbSet<League> Leagues { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<TeamsAndLeaguesView> TeamsAndLeaguesView { get; set; }
    public string DbPath { get; set; }
    
    // set certain custom options
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    // add connection string

    //    // SQL SERVER:
    //    // location of the Database = Data Source=(localdb)\\MSSQLocalDB
    //    // MSSQLocalDB -> Database Server built in Visual Studio
    //    // Database name -> InitialCatalog=FootballLeague_EFCore
    //    //optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLocalDB;" +
    //    //    "InitialCatalog=FootballLeague_EFCore; Encrypt=False");

    //    // SQL LITE:
    //    // File name -> Data Source=FootballLeague_EFCore.db
    //    optionsBuilder.UseSqlite($"Data Source={DbPath}")
    //    // Enable Lazy Loading
    //    .UseLazyLoadingProxies()
    //    // Disable tracking globally for all queries
    //    // Improves performance and reduces memory usage for read-only operations
    //    // Useful for APIs and web applications where entities are usually not updated
    //    // Tracking can still be enabled for specific queries using .AsTracking()
    //    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
    //    // Logs EF Core activity (like executed SQL queries) to the console
    //    // Useful for debugging and understanding what EF is doing under the hood
    //    // It logs everything from Information: Information → Warning → Error → Critical 
    //    .LogTo(Console.WriteLine, LogLevel.Information)

    //    // ⚠️ NOT FOR PRODUCTION
    //    // Includes actual parameter values in logs (e.g. user input, IDs, etc.)
    //    // Can expose sensitive data like emails, passwords, personal info
    //    .EnableSensitiveDataLogging()

    //    // Provides more detailed exception messages from EF Core
    //    // Helps debugging issues by showing deeper internal info
    //    // Can be enabled in production, but usually kept OFF unless troubleshooting
    //    .EnableDetailedErrors();
    //}

    // Seed Data + Entity Model Configuration
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ModelBuilder is an EF Core object used to configure
        // how C# classes map to the database.
        //
        // Inside OnModelCreating we configure:
        // - tables
        // - relationships
        // - keys
        // - indexes
        // - seed data
        // - views
        // - constraints
        //
        // This method runs when EF Core builds the internal model
        // for the DbContext.

        // Automatically scan the current assembly (project)
        // and apply all classes that implement: IEntityTypeConfiguration<T>
        //
        // Example:
        // - TeamConfiguration
        // - CoachConfiguration
        // - LeagueConfiguration
        //
        // This keeps configuration code separated and organized
        // instead of putting everything inside DbContext.
        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        // Configure a database VIEW instead of a normal table
        modelBuilder.Entity<TeamsAndLeaguesView>()

            // Views usually do not have Primary Keys
            // because they are read-only query results
            .HasNoKey()

            // Map this entity to SQL View:
            // vw_TeamsAndLeagues
            //
            // EF Core will query this view like a table:
            // SELECT * FROM vw_TeamsAndLeagues
            .ToView("vw_TeamsAndLeagues");

        // Register a custom database function with EF Core
        //
        // This tells EF Core:
        //
        // "When GetEarliestTeamMatch() is used inside a LINQ query,
        // translate it into a SQL database function call."
        //
        // EF Core will NOT execute the C# method body directly.
        // Instead, it converts the method into SQL.
        modelBuilder.HasDbFunction(

            // Locate the C# method using Reflection
            //
            // typeof(FootballLeagueDbContext)
            // -> search inside FootballLeagueDbContext class
            //
            // nameof(GetEarliestTeamMatch) -> method name to locate
            //
            // new[] { typeof(int) } -> method parameter types
            //
            // Here EF Core looks for: GetEarliestTeamMatch(int teamId)
            typeof(FootballLeagueDbContext)
                .GetMethod(nameof(GetEarliestTeamMatch), new[] { typeof(int) }))

            // Map the C# method to an actual SQL function name
            //
            // SQL function: fn_GetEarliestMatch
            // Example generated SQL: SELECT fn_GetEarliestMatch(1)
            .HasName("fn_GetEarliestMatch");
    }

    // Set Global Configurations for a particular Data Type
    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>()
                            .HaveMaxLength(100);
        configurationBuilder.Properties<decimal>()
                            .HavePrecision(16);
    }

    // Override EF Core SaveChangesAsync() method
    // This method executes automatically whenever:
    // await context.SaveChangesAsync();
    // is called anywhere in the application.

    // We customize it here to automatically:
    // - set audit fields
    // - track creation/modification information

    // Common audit fields:
    // - CreatedDate
    // - CreatedBy
    // - ModifiedDate
    // - ModifiedBy

    // Method returns integer -> represents number of
    // modified records
    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        // ChangeTracker
        //
        // EF Core internally tracks entities loaded/modified
        // inside current DbContext instance.
        //
        // Entries<BaseDomainModel>()
        // returns all tracked entities that inherit from:
        // BaseDomainModel
        
        // Example tracked entities:
        // - Team
        // - Coach
        // - League
        
        // Each "entry" contains:
        // - entity object
        // - tracking metadata
        // - entity state
        
        // EntityState examples:
        // - Added
        // - Modified
        // - Deleted
        // - Unchanged
        var entries =
            ChangeTracker.Entries<BaseDomainModel>()

            // Filter only entities that:
            // - are newly added
            // - or modified
            //
            // Ignore:
            // - unchanged entities
            // - deleted entities
            .Where(q => q.State == EntityState.Modified
            || q.State == EntityState.Added);

        // Loop through all matching tracked entities
        foreach (var entry in entries)
        {
            // entry.Entity
            //
            // Access the actual entity object itself.
            //
            // Example:
            // Team
            // Coach
            // League

            // Always update modification audit fields
            //
            // UTC time preferred for databases because:
            // - timezone independent
            // - consistent across servers/users
            entry.Entity.ModifiedDate = DateTime.UtcNow;

            // Example current user
          
            // In real applications this usually comes from:
            // - logged in user identity
            // - JWT token
            // - HttpContext user
            entry.Entity.ModifiedBy = "Sample User 1";

            // Additional logic ONLY for newly created entities
            if (entry.State == EntityState.Added)
            {
                // Set creation audit fields only once
                
                // Existing records should keep original
                // CreatedDate/CreatedBy values
                entry.Entity.CreatedDate = DateTime.UtcNow;
                entry.Entity.CreatedBy = "Sample User 2";
            }

            // Generate NEW unique Version value
            // Used for optimistic concurrency checking.
            // Every time entity is modified,
            // Version receives a completely new GUID value.

            // GUID = Globally Unique Identifier
            // Example: 7f2d1b6c-8f31-4f53-9a9f-2f8c5c0d71ab
            
            // EF Core later compares old Version value
            // with current database Version value.
            
            // If values differ: another user/process already modified row.
            // Result: EF Core throws DbUpdateConcurrencyException
           
            // This is a manual concurrency strategy,
            // often used with databases like SQLite
            // where automatic SQL Server RowVersion
            // is unavailable.
            entry.Entity.Version = Guid.NewGuid();
        }

        // Call original EF Core SaveChangesAsync() implementation
        //
        // This actually:
        // - generates SQL
        // - executes INSERT/UPDATE/DELETE statements
        // - saves data into database
        //
        // Task<int>
        // ----------
        // SaveChangesAsync returns:
        // int = number of affected database rows


        // Because database work is asynchronous, method returns: Task<int>
        // meaning:
        // "An asynchronous operation that will eventually
        // produce an integer result."
        return base.SaveChangesAsync(cancellationToken);
    }
    public DateTime GetEarliestTeamMatch(int Id) 
        => throw new NotImplementedException();
}

// Design-Time DbContext Factory
//
// Purpose: This factory teaches EF Core tools and Visual Studio
// how to manually create the DbContext during:
//
// - migrations
// - scaffolding
// - update-database
// - add-migration
//
// IMPORTANT:
// This is mainly for DESIGN-TIME tooling, not for normal application runtime.
//
// Runtime DbContext creation usually happens through:
// Program.cs + Dependency Injection.
//public class FootballLeagueDbContextFactory
//    : IDesignTimeDbContextFactory<FootballLeagueDbContext>
//{

//    // EF Core tooling calls this method automatically
//    // whenever it needs a DbContext instance.
//    //
//    // Example:
//    // - Add-Migration
//    // - Update-Database
//    // - Scaffold Controller
//    //
//    // args = optional command-line arguments
//    public FootballLeagueDbContext CreateDbContext(string[] args)
//    {
//        // Get special Windows folder: LocalAppData
//        // Example: C:\Users\Tom\AppData\Local

//        // SQLite database file is stored there.
//        var folder = Environment.SpecialFolder.LocalApplicationData;
//        // Convert special folder enum into actual path string
//        var path = Environment.GetFolderPath(folder);

//        // Build configuration manually

//        // Since Program.cs is NOT running during scaffolding,
//        // we must manually load appsettings.json ourselves.
//        IConfigurationRoot configuration = new ConfigurationBuilder()

//            // Set current working directory as base path
//            // so appsettings.json can be located
//            .SetBasePath(Directory.GetCurrentDirectory())

//            // Load appsettings.json configuration file
//            //
//            // Contains:
//            // - connection strings
//            // - application settings
//            .AddJsonFile("appsettings.json")

//            // Build final configuration object
//            .Build();

//        // Combine:
//        // - LocalAppData folder
//        // - SQLite database filename from appsettings.json
//        //
//        // Example result: C:\Users\Tom\AppData\Local\FootballLeague.db
//        var dbPath = Path.Combine(
//            path,
//            configuration.GetConnectionString("SQLiteDatabaseConnection")
//        );

//        // Manually create EF Core DbContext options
//        //
//        // Normally ASP.NET Core Dependency Injection
//        // creates these automatically at runtime.
//        //
//        // But tooling must create them manually.
//        var optionsBuilder =
//            new DbContextOptionsBuilder<FootballLeagueDbContext>();

//        // Configure EF Core to use SQLite provider
//        // Data Source = SQLite database file path
//        //
//        // Example generated connection string:
//        // Data Source=C:\Users\Tom\AppData\Local\FootballLeague.db
//        optionsBuilder.UseSqlite($"Data Source={dbPath}");

//        // Create and return DbContext instance
//        //
//        // Pass configured EF Core options into constructor
//        return new FootballLeagueDbContext(optionsBuilder.Options);
//    }
//}

// Design Time -> simpler solution that WORKS (path problem)!
public class FootballLeagueDbContextFactory
    : IDesignTimeDbContextFactory<FootballLeagueDbContext>
{
    // Design-time simpler version
    public FootballLeagueDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<FootballLeagueDbContext>();

        optionsBuilder.UseSqlite(
            "Data Source=FootballLeague.db");

        return new FootballLeagueDbContext(optionsBuilder.Options);
    }
}