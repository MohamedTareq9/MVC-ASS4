using MVC_ASS2.Models;
using MVC_ASS2.Entites;
using MVC_ASS2.repositories.Interfaces;
using MVC_ASS2.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MVC_ASS2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IplanRepository planRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public PlanService(
            [FromKeyedServices("plan")] IplanRepository planRepository,
            [FromKeyedServices("membership")] IMemberShipRepository memberShipRepository)
        {
            this.planRepository = planRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<Plans>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await planRepository.GetAllPlansAsync(ct);
        }

        public async Task<UpdatedPlanViewModel?> GetPlanForEditAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanById(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return null;
            }

            return new UpdatedPlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
        }

        public async Task<PlanServiceResult> UpdatePlanAsync(
            int id,
            UpdatedPlanViewModel updatedPlan,
            CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanById(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return PlanServiceResult.NotFoundOrInactive;
            }

            var isActiveMembership = await memberShipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (isActiveMembership)
            {
                return PlanServiceResult.HasActiveMembership;
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var result = await planRepository.UpdatePlanAsync(plan, ct);
            return result > 0 ? PlanServiceResult.Updated : PlanServiceResult.Failed;
        }

        public async Task<PlanServiceResult> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanById(id, ct);

            if (plan == null)
            {
                return PlanServiceResult.NotFound;
            }

            if (plan.IsActive)
            {
                var isActiveMembership = await memberShipRepository.AnyAsync(
                    m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

                if (isActiveMembership)
                {
                    return PlanServiceResult.HasActiveMembership;
                }
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            var result = await planRepository.UpdatePlanAsync(plan, ct);

            if (result <= 0)
            {
                return PlanServiceResult.Failed;
            }

            return plan.IsActive ? PlanServiceResult.Activated : PlanServiceResult.Deactivated;
        }
    }
}
