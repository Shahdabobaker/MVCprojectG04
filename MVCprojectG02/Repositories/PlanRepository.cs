using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;
    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public IEnumerable<Plan> GetAll()
    {
        return _dbContext.Plans.AsNoTracking().ToList();
    }
    public Plan? GetById(int id)
    {
        return _dbContext.Plans.Find(id);
    }
    public int Update(Plan plan)
    {
        _dbContext.Plans.Update(plan);
        return _dbContext.SaveChanges();
    }
    public bool HasActiveMemberships(int planId)
    {
        return _dbContext.Memberships.Any(m => m.PlanId == planId && m.EndDate > DateTime.Now);
    }
}