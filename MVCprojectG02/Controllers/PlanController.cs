using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;

namespace MVCprojectG02.Controllers;

public class PlanController : Controller
{
    private readonly GymDbContext _context;

    public PlanController(GymDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var plans = _context.Plans.AsNoTracking().ToList();
        return View(plans);
    }
}