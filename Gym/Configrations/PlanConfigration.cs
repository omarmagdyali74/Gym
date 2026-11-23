using Gym.Entity;
using Microsoft.EntityFrameworkCore;

namespace Gym.Configrations
{

    public class PlanConfigration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable(x=>
            {
                x.HasCheckConstraint("DurationDays_constraint", "DurationDays between 1 AND 365");
            });
        }
    }
}
