using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {

            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            
            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);


            builder.Property(x => x.Phone).IsUnicode();
            builder.Property(x => x.Email).IsUnicode();


            builder.ComplexProperty(x => x.Address);


            builder.ToTable(t => {

                t.HasCheckConstraint("Ch-Email", "[Email] Like '_%@_%.'");
                t.HasCheckConstraint("Ch-Phone", "[Phone] Like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
                }


                ); 

            
        }
    }
}
