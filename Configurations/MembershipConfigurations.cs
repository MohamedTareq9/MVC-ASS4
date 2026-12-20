using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_ASS2.Entites;

namespace MVC_ASS2.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("getdate()");
            builder.HasOne(x => x.Plan).WithMany(x => x.PlanSubscriptions).HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
