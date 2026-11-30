using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlans();
    UpdatePlanViewModel? GetPlanToUpdate(int id);
    bool HasActiveMemberships(int planId);
    bool UpdatePlan(int id, UpdatePlanViewModel model);
    bool ToggleStatus(int id);
}