using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkCore.Domain;

// Base Data Model
// Abstract -> cannot be instantiated
public abstract class BaseDomainModel
{
    // Id -> recognized as a Primary Key by EF Core
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; }

    // Audit columns -> track what time someting is
    // created or modified and by who
    public DateTime ModifiedDate { get; set; }

    // can be nullable -> for seeding purposses
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }

    [ConcurrencyCheck]
    public Guid Version {  get; set; }
}

