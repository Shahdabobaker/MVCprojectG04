using MVCprojectG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVCprojectG02.Configurations;

public class MemberConfiguration : GymUserConfiguration<Member>
{
    public override void Configure(EntityTypeBuilder<Member> builder)
    {
        base.Configure(builder);
        builder.Property(m => m.CreatedAt).HasColumnName("JoinDate");

        builder.Property(m => m.Photo)
               .HasColumnType("varchar(200)")
               .IsRequired(false);
    }
}