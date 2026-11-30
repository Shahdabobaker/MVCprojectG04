using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    public PlanService(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }
    public IEnumerable<PlanViewModel> GetAllPlans()
    {
        var plans = _planRepository.GetAll();

        return plans.Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        }).ToList();
    }

    public UpdatePlanViewModel? GetPlanToUpdate(int id)
    {
        if (id <= 0)
            return null;

        var plan = _planRepository.GetById(id);
        if (plan is null)
            return null;

        return new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public bool HasActiveMemberships(int planId)
    {
        return _planRepository.HasActiveMemberships(planId);
    }

    public bool UpdatePlan(int id, UpdatePlanViewModel model)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
            return false;
        if (_planRepository.HasActiveMemberships(id))
            return false;
        plan.Description = model.Description.Trim();
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        return _planRepository.Update(plan) > 0;
    }

    public bool ToggleStatus(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
            return false;
        if (plan.IsActive && _planRepository.HasActiveMemberships(id))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return _planRepository.Update(plan) > 0;
    }
}