using AutoMapper;
using MVCprojectG02.Entities;
using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        var members = _memberRepository.GetAll();
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        if (id <= 0)
            return null;

        var member = _memberRepository.GetByIdWithMemberships(id);
        if (member is null)
            return null;

        return _mapper.Map<MemberDetailsViewModel>(member);
    }

    public bool CreateMember(CreateMemberViewModel model, out string? error)
    {
        error = null;

        if (_memberRepository.EmailExists(model.Email))
        {
            error = "This email is already used by another member.";
            return false;
        }

        if (_memberRepository.PhoneExists(model.Phone))
        {
            error = "This phone is already used by another member.";
            return false;
        }

        var member = _mapper.Map<Member>(model);
        member.CreatedAt = DateTime.Now;

        return _memberRepository.Add(member);
    }

    public EditMemberViewModel? GetMemberForEdit(int id)
    {
        if (id <= 0)
            return null;

        var member = _memberRepository.GetById(id);
        if (member is null)
            return null;

        return _mapper.Map<EditMemberViewModel>(member);
    }

    public bool? UpdateMember(int id, EditMemberViewModel model, out string? error)
    {
        error = null;

        var member = _memberRepository.GetById(id);
        if (member is null)
            return null;

        if (_memberRepository.EmailExists(model.Email, id))
        {
            error = "This email is already used by another member.";
            return false;
        }

        if (_memberRepository.PhoneExists(model.Phone, id))
        {
            error = "This phone is already used by another member.";
            return false;
        }

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;

        return _memberRepository.Update(member);
    }

    public bool DeleteMember(int id, out string? error)
    {
        error = null;

        var member = _memberRepository.GetById(id);
        if (member is null)
        {
            error = "Member was not found.";
            return false;
        }

        if (_memberRepository.HasActiveMembership(id))
        {
            error = "Can't delete a member with an active membership.";
            return false;
        }

        return _memberRepository.Delete(id);
    }
}