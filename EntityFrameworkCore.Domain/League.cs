using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Domain;

public class League : BaseDomainModel
{
    // String -> Varchar in Database
    // Nullable also in the Database
    public string? Name { get; set; }

    // Navigation property
    // One League -> Many Teams (can have no Teams)
    public virtual List<Team> Teams { get; set; } = new List<Team>();
}
