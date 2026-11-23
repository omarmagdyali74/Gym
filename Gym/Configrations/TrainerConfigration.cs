using Gym.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configrations
{
    public class TrainerConfigration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(b => b.Name).HasColumnType("VarChar(50)");
            builder.Property(b => b.Email).HasColumnType("VarChar(100)");
            builder.Property(b => b.phone).HasColumnType("VarChar(11)");
            builder.ComplexProperty(b => b.address);
            builder.HasIndex(b => b.phone).IsUnique();
            builder.HasIndex(b => b.Email).IsUnique();
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("email_constaraint", "Email like '_%@ _%. _%' ");
                x.HasCheckConstraint("phone_constaraint", "len(Phone)=11 And (Phone like'011%' OR Phone like'012%' OR Phone like'010%' OR Phone like'015%')");

            });


        }
    }
}
