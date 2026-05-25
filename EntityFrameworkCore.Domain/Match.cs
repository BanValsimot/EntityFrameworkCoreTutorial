namespace EntityFrameworkCore.Domain;

public class Match : BaseDomainModel
{
    public int HomeTeamScore { get; set; }
    public int AwayTeamScore { get; set; }
    public decimal TicketPrice { get; set; }
    public DateTime Date { get; set; }
    // Navigation Property
    public virtual Team HomeTeam { get; set; }
    // Foregin Key
    public int HomeTeamId { get; set; }
    // Navigation Property
    public virtual Team AwayTeam { get; set; }
    // Foregin Key
    public int AwayTeamId { get; set; }
    // TeamId -> EF would recognize it as Foreign Key in this form
}
