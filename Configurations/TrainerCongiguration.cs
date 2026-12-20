using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_ASS2.Entites;

namespace MVC_ASS2.Configurations
{



    public class TrainerCongiguration : GymUserCongiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);//**
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("getdate()");
        }
    }

}