using Gym.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.StartDate).HasDefaultValueSql("GETDATE()");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Capacity_Constraint", "Capacity between 1 AND 25");
                x.HasCheckConstraint("startdate_constraint", "StartDate<EndDate");
            });
            builder.HasOne(S => S.Trainer).WithMany(R => R.sessions).HasForeignKey(s => s.TrainerID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
