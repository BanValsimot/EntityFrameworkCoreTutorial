using EnityFrameworkCore.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register MVC/API controllers in ASP.NET Core
// AddControllers(): Enables API controller support in the application.

// This allows ASP.NET Core to:
// - detect controllers
// - handle HTTP requests
// - return JSON responses
builder.Services.AddControllers()

    // Configure JSON serialization settings
    // ASP.NET Core automatically converts C# objects
    // into JSON when returning API responses
    // Example: Team object -> JSON response
    .AddJsonOptions(options =>
    {
        // Configure serializer behavior for object references
        // ReferenceHandler.IgnoreCycles prevents crashes caused by:
        // circular object references / object cycles
        //
        // Example cycle:
        // Team -> Coach -> Team -> Coach

        // Without IgnoreCycles:
        // JSON serializer would recurse forever and throw exception.
        //
        // Common in EF Core because navigation properties
        // often reference each other.
        //
        // Example:
        // Team has Coach
        // Coach has Team
        //
        // IgnoreCycles tells serializer:
        // "If object was already serialized earlier,
        // stop traversing it again."
        //
        // This prevents:
        // System.Text.Json.JsonException:
        // "A possible object cycle was detected"
        //
        // IMPORTANT:
        // DTOs are usually a better long-term solution,
        // because they:
        // - avoid cycles naturally
        // - reduce payload size
        // - improve API design
        // - improve security
        //
        // IgnoreCycles is mainly a convenience/safety feature.
        options.JsonSerializerOptions.ReferenceHandler
            = ReferenceHandler.IgnoreCycles;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Build connection string (usually done in appsettings.json)
// -------------------------------------------------------------
// SQL SERVER:
// location of the Database = Data Source=(localdb)\\MSSQLocalDB
// MSSQLocalDB -> Database Server built in Visual Studio
// Database name -> InitialCatalog=FootballLeague_EFCore
//optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLocalDB;" +
//    "InitialCatalog=FootballLeague_EFCore; Encrypt=False");
// -------------------------------------------------------------

// SQLite SERVER:
// get all the values from appsettings.json
var databaseName = builder.Configuration
    .GetConnectionString("SqliteDatabaseConnectionString");

// Gets a special system folder (LocalApplicationData)
// This is a standard OS location for app-specific data
var folder = Environment.SpecialFolder.LocalApplicationData;

// Converts that special folder into a real file system path
// Example (Windows): C:\Users\YourUser\AppData\Local
var path = Environment.GetFolderPath(folder);

// Combines the folder path with the database file name
// Result: C:\Users\YourUser\AppData\Local\FootballLeague_EFCore.db
var dbPath = Path.Combine(path, databaseName);

var connectionString = $"Data Source = {dbPath}";

// Options when DB Context object is created
builder.Services.AddDbContext<FootballLeagueDbContext>
    (options =>
    {
        // add connection string
        options.UseSqlite(connectionString)
        // Enable Lazy Loading
        .UseLazyLoadingProxies()
        // Disable tracking globally for all queries
        // Improves performance and reduces memory usage for read-only operations
        // Useful for APIs and web applications where entities are usually not updated
        // Tracking can still be enabled for specific queries using .AsTracking()
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
        // Logs EF Core activity (like executed SQL queries) to the console
        // Useful for debugging and understanding what EF is doing under the hood
        // It logs everything from Information:
        // Information ? Warning ? Error ? Critical 
        .LogTo(Console.WriteLine, LogLevel.Information);

        // options ONLY for Development environment
        if (!builder.Environment.IsProduction())
        {
            // ?? NOT FOR PRODUCTION
            // Includes actual parameter values in logs (e.g. user input, IDs, etc.)
            // Can expose sensitive data like emails, passwords, personal info
            options.EnableSensitiveDataLogging();

            // Provides more detailed exception messages from EF Core
            // Helps debugging issues by showing deeper internal info
            // Can be enabled in production, but usually kept OFF
            // unless troubleshooting
            options.EnableDetailedErrors();
        }
        ;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
