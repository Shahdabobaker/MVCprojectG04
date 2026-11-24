using MVCprojectG02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVCprojectG02.Configurations;

// Rules shared by Member and Trainer
public abstract class GymUserConfiguration<T> : BaseEntityConfiguration<T> where T : GymUser
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);

        builder.Property(u => u.Name)
               .HasColumnType("varchar(50)")
               .IsRequired();

        builder.Property(u => u.Email)
               .HasColumnType("varchar(100)")
               .IsRequired();

        builder.Property(u => u.Phone)
               .HasColumnType("varchar(11)")
               .IsRequired();

        builder.Property(u => u.DateOfBirth).IsRequired();
        builder.Property(u => u.Gender).IsRequired();

        // Email and phone must be unique
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Phone).IsUnique();

        // Valid email format + Egyptian phone: (010|011|012|015) followed by 8 digits
        builder.ToTable(t =>
        {
            t.HasCheckConstraint($"CK_{typeof(T).Name}s_Email", "[Email] LIKE '_%@_%._%'");
            t.HasCheckConstraint($"CK_{typeof(T).Name}s_Phone",
                "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        });

        // Address is stored inside the same table:
        // Address_BuildingNumber, Address_Street, Address_City
        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.BuildingNumber).IsRequired();
            address.Property(a => a.Street).HasColumnType("varchar(30)").IsRequired();
            address.Property(a => a.City).HasColumnType("varchar(30)").IsRequired();
        });
    }
}