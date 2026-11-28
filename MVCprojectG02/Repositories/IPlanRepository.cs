using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IPlanRepository
{
    IEnumerable<Plan> GetAll();
    Plan? GetById(int id);
    int Update(Plan plan);
    bool HasActiveMemberships(int planId);
}