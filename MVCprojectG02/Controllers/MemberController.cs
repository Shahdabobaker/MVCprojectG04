using Microsoft.AspNetCore.Mvc;
using MVCprojectG02.Services;

namespace MVCprojectG02.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public IActionResult Index()
    {
        var members = _memberService.GetAllMembers();
        return View(members);
    }

    public IActionResult Details(int id)
    {
        var member = _memberService.GetMemberDetails(id);

        if (member is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }
}