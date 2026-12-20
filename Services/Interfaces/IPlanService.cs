using MVC_ASS2.Entites;
using MVC_ASS2.Models;

namespace MVC_ASS2.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatedPlanViewModel?> GetPlanForEditAsync(int id, CancellationToken ct = default);
        Task<PlanServiceResult> UpdatePlanAsync(int id, UpdatedPlanViewModel updatedPlan, CancellationToken ct = default);
        Task<PlanServiceResult> ToggleStatusAsync(int id, CancellationToken ct = default);
    }

    public enum PlanServiceResult
    {
        Updated,
        Activated,
        Deactivated,
        NotFoundOrInactive,
        NotFound,
        HasActiveMembership,
        Failed
    }
}
