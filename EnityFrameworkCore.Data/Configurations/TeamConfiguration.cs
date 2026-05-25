using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EnityFrameworkCore.Data.Configurations;

// Teams table configuration file
internal class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    // Configure Entity
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        // Create a database index for the Name column
        // Indexes improve search/query performance
        // IsUnique() prevents duplicate team names in the database
        // Example: two teams cannot both be called "Barcelona"
        //builder.HasIndex(q => q.Name).IsUnique();

        // Composite UNIQUE index configuration
        // Creates ONE index using MULTIPLE columns together:
        // - CoachId
        // - LeagueId
        //
        // This is called a: Composite Index
        // Database uses BOTH columns together
        // when searching/filtering records.
        builder.HasIndex(q => new
        {
            q.CoachId,
            q.LeagueId
        }).IsUnique();

        // Restrict number of charachters in Team Name
        // Overwritte default null-value possibility
        builder.Property(q => q.Name)
            .HasMaxLength(100)
            .IsRequired();

        // Configure Version property as SQL Server RowVersion column.
        // RowVersion is commonly used for:
        // Optimistic Concurrency Control.

        // EF Core automatically treats this property as:
        // - concurrency token
        // - auto-generated database value
        // SQL Server automatically changes RowVersion value
        // every time the row is updated.
        // This allows EF Core to detect whether:
        // another user/process modified the same row
        // before SaveChanges() executes.

        // Example generated SQL:
        // UPDATE Teams
        // SET Name = 'Rijeka'
        // WHERE Id = 1
        // AND Version = @originalVersion

        // If Version no longer matches:
        // - 0 rows updated
        // - EF Core throws DbUpdateConcurrencyException

        // q => q.Version
        // ----------------
        // Lambda expression selecting:
        // Version property from Team entity.
        //builder.Property(q => q.Version).IsRowVersion();

        // For SQLite Server:
        builder.Property(q => q.Version).IsConcurrencyToken();

        // Configure database table mapping
        // By default EF Core would already map Team entity to table named: Teams
        // But here we additionally configure:
        // Temporal Table support.
        // Temporal Tables automatically keep history of changes.

        // Database stores:
        // - old versions of rows
        // - update history
        // - delete history

        // Useful for:
        // - auditing
        // - restoring previous values
        // - tracking historical changes

        // Example:
        // Team name changed: "Rijeka" -> "HNK Rijeka"
        // Temporal table can preserve old value/history.
        //
        // NOTE:
        // Full Temporal Table support is mainly available in SQL Server.
        // SQLite has limited/no true temporal support.
        builder.ToTable("Teams", b => b.IsTemporal());

        // Configure relationship:
        // One Team -> Many Home Matches
        // A Team can appear as the HomeTeam in many Match records
        builder.HasMany(m => m.HomeMatches)

            // Each Match has one HomeTeam navigation property
            // Match.HomeTeam points back to the Team entity
            .WithOne(q => q.HomeTeam)

            // Foreign key stored in Match table
            // HomeTeamId links Match -> Team
            .HasForeignKey(q => q.HomeTeamId)

            // Prevent cascade delete
            // Deleting a Team will NOT automatically delete related Matches
            // Restrict prevents accidental removal of historical match data
            .OnDelete(DeleteBehavior.Restrict);

        // Second relationship
        builder.HasMany(m => m.AwayMatches)
               .WithOne(q => q.AwayTeam)
               .HasForeignKey(q => q.AwayTeamId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
                new Team
                {
                    // Primary Key needs to be added in this case
                    Id = 1,
                    Name = "Tivoli Gardens F.C.",
                    CreatedDate = new DateTime(2023, 09, 01),
                    LeagueId = 1,
                    CoachId = 1
                },
                new Team
                {
                    Id = 2,
                    Name = "Waterhouse F.C.",
                    CreatedDate = new DateTime(2023, 09, 01),
                    LeagueId = 1,
                    CoachId = 2
                },
                new Team
                {
                    Id = 3,
                    Name = "Humble Lions F.C.",
                    CreatedDate = new DateTime(2023, 09, 01),
                    LeagueId = 1,
                    CoachId = 3
                }
            );
    }
}
