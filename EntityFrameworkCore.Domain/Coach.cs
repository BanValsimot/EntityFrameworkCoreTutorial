using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Domain;

// Parent in one-to-one relationship 
// NO FK! 
// Coach may belong to no team 
// Team needs a coach
public class Coach : BaseDomainModel
{
    // Navigation Property
    [MaxLength(100)]
    [Required]
    public virtual Team? Team { get; set; }

    // String -> Varchar in Database
    // Not-nullable also in the Database
    public string Name { get; set; }
}


