using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnityFrameworkCore.Data.Migrations;

/// <inheritdoc />
public partial class AddingTeamLeaguesAndCoachesView : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // execute hand-made script 
        migrationBuilder.Sql(@"
                CREATE VIEW vw_TeamsAndLeagues
                AS
                SELECT t.Name, l.Name AS LeagueName
                FROM Teams AS t
                LEFT JOIN Leagues AS l ON t.LeagueId = l.Id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"DROP VIEW vw_TeamsAndLeagues");
    }
}
