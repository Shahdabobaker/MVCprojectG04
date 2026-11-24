using MVCprojectG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVCprojectG02.Configurations;

public class MembershipConfiguration : BaseEntityConfiguration<Membership>
{
    public override void Configure(EntityTypeBuilder<Membership> builder)
    {
        base.Configure(builder);
        builder.Property(m => m.StartDate).HasDefaultValueSql("GETDATE()");
        builder.Property(m => m.EndDate).IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_Memberships_EndDate", "[EndDate] > [StartDate]"));

        builder.HasOne(m => m.Member)
               .WithMany(x => x.Memberships)
               .HasForeignKey(m => m.MemberId)
               .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(m => m.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(m => m.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}