using MVCprojectG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVCprojectG02.Configurations;

public class SessionConfiguration : BaseEntityConfiguration<Session>
{
    public override void Configure(EntityTypeBuilder<Session> builder)
    {
        base.Configure(builder);

        builder.Property(s => s.Description).IsRequired().HasMaxLength(250);
        builder.Property(s => s.Capacity).IsRequired();
        builder.Property(s => s.StartDate).IsRequired();
        builder.Property(s => s.EndDate).IsRequired();
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
            t.HasCheckConstraint("CK_Sessions_EndDate", "[EndDate] > [StartDate]");
        });
        builder.HasOne(s => s.Trainer)
               .WithMany(t => t.Sessions)
               .HasForeignKey(s => s.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}