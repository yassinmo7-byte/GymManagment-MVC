using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {

        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {

            base.Configure(builder);

            builder.Property(t => t.CreatedAt)
                
                .HasDefaultValueSql("GETDATE()");


            builder.Property(t=> t.HireDate)

              .HasDefaultValueSql("GETDATE()");




        }



    }
}
