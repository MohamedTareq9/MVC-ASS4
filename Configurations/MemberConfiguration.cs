using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_ASS2.Entites;
namespace MVC_ASS2.Configurations

{
    public class MemberConfiguration: GymUserCongiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.CreatedAt).HasColumnName("JoinDate").HasDefaultValueSql("getdate()");
        }
    
    }
}
