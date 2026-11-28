using Microsoft.AspNetCore.Mvc;
using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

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
    public IActionResult Edit(int id)
    {
        if (id <= 0)
            return NotFound();

        var plan = _planRepository.GetById(id);

        if (plan is null)
            return NotFound();
        if (_planRepository.HasActiveMemberships(id))
        {
            TempData["ErrorMessage"] = $"'{plan.Name}' has active memberships, so it can't be edited until they end.";
            return RedirectToAction(nameof(Index));
        }
        var model = new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        ViewBag.MaxDays = 365;   
        return View(model);     
    }
    [HttpPost]                   
    [ValidateAntiForgeryToken]    
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)   
    {
        if (id <= 0)
            return NotFound();

        var plan = _planRepository.GetById(id);
        if (plan is null)
            return NotFound();

        if (_planRepository.HasActiveMemberships(id))
        {
            TempData["ErrorMessage"] = $"'{plan.Name}' has active memberships, so it can't be edited until they end.";
            return RedirectToAction(nameof(Index));
        }
        if (!ModelState.IsValid)
        {
            model.PlanName = plan.Name;   
            ViewBag.MaxDays = 365;        
            return View(model);
        }
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        _planRepository.Update(plan);
        TempData["SuccessMessage"] = $"Plan '{plan.Name}' was updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}