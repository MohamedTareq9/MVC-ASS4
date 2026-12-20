using MVC_ASS2.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_ASS2.Configurations
{



    public class GymUserCongiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(50).HasColumnType("varchar");
            builder.Property(x => x.Phone).HasMaxLength(11).HasColumnType("varchar");
            builder.ComplexProperty(x => x.Address);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(e =>
            {
                e.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '_%_%@_%._%'");
                e.HasCheckConstraint("GymUser_PhoneCheck", "Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%' AND LEN(Phone) = 11");
            });

        }
    }
}
