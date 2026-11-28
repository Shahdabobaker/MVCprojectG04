using Microsoft.AspNetCore.Mvc;
using MVCprojectG02.Repositories;

namespace MVCprojectG02.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    public IActionResult Index()
    {
        var plans = _planRepository.GetAll();
        return View(plans);
    }
}