using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnityFrameworkCore.Data.Configurations;

internal class CoachConfiguration : IEntityTypeConfiguration<Coach>
{
    public void Configure(EntityTypeBuilder<Coach> builder)
    {
        builder.HasData(
        new Coach
        {
            // Primary Key needs to be added in this case
            Id = 1,
            Name = "Tim Borrow",
        },
            new Coach
            {
                Id = 2,
                Name = "Quincy As",
            },
            new Coach
            {
                Id = 3,
                Name = "Jose Ortega",
            }
        );
    }
}