using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IMemberRepository
{
    IEnumerable<Member> GetAll();
    Member? GetByIdWithMemberships(int id);
}