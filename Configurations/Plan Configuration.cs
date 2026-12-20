using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_ASS2.Entites;

namespace MVC_ASS2.Configurations
{
    public class Plan_Configuration:IEntityTypeConfiguration<Plans>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plans> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("getdate()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("DurationConstraint", "DurationDays between 1 and 365");
            });
        }
    
    }
}
