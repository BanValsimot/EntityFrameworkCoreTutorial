using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnityFrameworkCore.Data.Configurations;
internal class LeagueConfiguration : IEntityTypeConfiguration<League>
{
    public void Configure(EntityTypeBuilder<League> builder)
    {
        builder.HasData(
        new League
        {
            // Primary Key needs to be added in this case
            Id = 1,
            Name = "Jamaica Premiere League",
            CreatedDate = new DateTime(2023, 09, 01)
        },
            new League
            {
                Id = 2,
                Name = "English Premiere League",
                CreatedDate = new DateTime(2023, 09, 01)
            },
            new League
            {
                Id = 3,
                Name = "La Liga",
                CreatedDate = new DateTime(2023, 09, 01)
            }
        );
    }
}
