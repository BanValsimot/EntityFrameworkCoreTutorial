using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkCore.Domain;

public class Team : BaseDomainModel
{
    // String -> Varchar in Database
    // Nullable also in the Database
    public string? Name { get; set; }

    // Navigation Property for the Coach
    public virtual Coach Coach { get; set; }

    // FK -> associate Team with the Coach
    public int CoachId { get; set; }

    // Navigation Property
    public virtual League? League { get; set; }

    // associate Team with League
    // null -> can belong to no League
    public int? LeagueId { get; set; }

    // Marks this property as a Concurrency Token
    // (SQL Server ONLY)
    // EF Core uses this column to detect:
    // concurrent/conflicting updates
    // Prevents accidental overwriting of changes
    // made by another user/process.

    // Example:
    // User A and User B load same Team record.
    // User A updates and saves first.
    // Database Version value changes automatically.
    // User B then tries to save OLD data.
    // EF Core detects Version mismatch and throws:
    // DbUpdateConcurrencyException
    //
    // byte[]
    // SQL Server rowversion/timestamp columns
    // are stored internally as binary data,
    // therefore EF Core maps them to byte[].
    //
    // SQL Server automatically updates this value
    // every time the row changes.
    //[Timestamp]
    //public byte[] Version { get; set; }

    // For SQLite Server:
    //[ConcurrencyCheck]
    //public Guid Version { get; set; }

    // Navigation Properties
    // Initialized -> avoid null exceptions
    public virtual List<Match> HomeMatches { get; set; } = new List<Match>();
    public virtual List<Match> AwayMatches { get; set; } = new List<Match>();
}

