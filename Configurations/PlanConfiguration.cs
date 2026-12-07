using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(m => m.CreatedAt)
                //.HasColumnName("JoinDate")
                .HasDefaultValueSql("GETDATE()");


            builder.ToTable(p =>
            {
                p.HasCheckConstraint("Ch-DurationDays", "[DurationDays] between 1 and 365");


            });
        }
    }
}
