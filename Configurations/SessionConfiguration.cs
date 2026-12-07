using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(m => m.CreatedAt)
                         //.HasColumnName("JoinDate")
                         .HasDefaultValueSql("GETDATE()");



            builder.ToTable(s =>
            {

                s.HasCheckConstraint("Chk-Capicity ", "[Capicity] between 1 and 25");
                s.HasCheckConstraint("Chk-EndStartDate ", "[EndDate] > [StartDate]");


            } );

        }
    }
}
