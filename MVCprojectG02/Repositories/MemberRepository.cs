using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;

    public MemberRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IEnumerable<Member> GetAll()
    {
        return _dbContext.Members
                         .AsNoTracking()
                         .OrderBy(m => m.Name)
                         .ToList();
    }

    public Member? GetByIdWithMemberships(int id)
    {
        return _dbContext.Members
                         .AsNoTracking()
                         .Include(m => m.Memberships)
                         .ThenInclude(ms => ms.Plan)
                         .FirstOrDefault(m => m.Id == id);
    }
}