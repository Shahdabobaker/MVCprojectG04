using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        var members = _memberRepository.GetAll();

        return members.Select(m => new MemberViewModel
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Phone = m.Phone,
            Gender = m.Gender.ToString()
        }).ToList();
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        if (id <= 0)
            return null;

        var member = _memberRepository.GetByIdWithMemberships(id);
        if (member is null)
            return null;

        var membership = member.Memberships
                               .OrderByDescending(ms => ms.StartDate)
                               .FirstOrDefault();

        return new MemberDetailsViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            PlanName = membership?.Plan.Name,
            MembershipStartDate = membership?.StartDate.ToShortDateString(),
            MembershipEndDate = membership?.EndDate.ToShortDateString(),
            MembershipStatus = membership?.Status
        };
    }
}