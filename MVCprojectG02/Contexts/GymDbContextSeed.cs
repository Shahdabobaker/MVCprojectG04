using MVCprojectG02.Entities;
using MVCprojectG02.Entities.Enum;

namespace MVCprojectG02.Contexts;

public static class GymDbContextSeed
{
    public static void SeedMembers(GymDbContext context)
    {
        if (context.Members.Any())
            return;

        var members = new List<Member>
        {
            new Member
            {
                Name = "Mohamed Ahmed",
                Email = "Mohamed@gmail.com",
                Phone = "01512345678",
                DateOfBirth = new DateTime(1998, 12, 31),
                Gender = Gender.Male,
                Address = new Address { BuildingNumber = 15, Street = "El Thahrir", City = "Giza" }
            },
            new Member
            {
                Name = "Omar Osama",
                Email = "Omar@gmail.com",
                Phone = "01512345456",
                DateOfBirth = new DateTime(2000, 5, 14),
                Gender = Gender.Male,
                Address = new Address { BuildingNumber = 8, Street = "Nasr Street", City = "Cairo" }
            },
            new Member
            {
                Name = "Salma Yasser",
                Email = "Salma@gmail.com",
                Phone = "01212344446",
                DateOfBirth = new DateTime(2002, 9, 3),
                Gender = Gender.Female,
                Address = new Address { BuildingNumber = 21, Street = "Corniche", City = "Alexandria" }
            }
        };

        context.Members.AddRange(members);
        context.SaveChanges();

        var vip = context.Plans.FirstOrDefault(p => p.Name == "VIP Plan");
        var basic = context.Plans.FirstOrDefault(p => p.Name == "Basic Plan");

        if (vip is not null)
        {
            context.Memberships.Add(new Membership
            {
                MemberId = members[0].Id,
                PlanId = vip.Id,
                StartDate = new DateTime(2026, 11, 22),
                EndDate = new DateTime(2027, 11, 22)
            });
        }

        if (basic is not null)
        {
            context.Memberships.Add(new Membership
            {
                MemberId = members[1].Id,
                PlanId = basic.Id,
                StartDate = new DateTime(2026, 9, 1),
                EndDate = new DateTime(2026, 10, 1)
            });
        }

        context.SaveChanges();
    }
}