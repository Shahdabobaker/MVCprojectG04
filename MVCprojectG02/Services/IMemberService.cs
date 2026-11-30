using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();
    MemberDetailsViewModel? GetMemberDetails(int id);
}