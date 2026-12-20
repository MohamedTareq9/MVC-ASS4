using Microsoft.AspNetCore.Mvc;
using MVC_ASS2.Models;
using MVC_ASS2.Services.Interfaces;

namespace MVC_ASS2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            CancellationToken ct = default)
        {
            var updatedPlanViewModel = await planService.GetPlanForEditAsync(id, ct);

            if (updatedPlanViewModel == null)
            {
                return RedirectToAction("index");
            }

            return View(updatedPlanViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            UpdatedPlanViewModel UpdatedPlan,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                UpdatedPlan.Id = id;
                return View(UpdatedPlan);
            }

            var result = await planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (result == PlanServiceResult.NotFoundOrInactive)
            {
                TempData[key: "ErrorMessage"] = "Plan is NULL OR NON ACTIVE";
                return RedirectToAction("index");
            }

            if (result == PlanServiceResult.HasActiveMembership)
            {
                TempData[key: "ErrorMessage"] = "Plan is Run";
                return RedirectToAction("index");
            }

            if (result == PlanServiceResult.Updated)
            {
                TempData[key: "SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("index");
            }

            TempData[key: "ErrorMessage"] = "Plan Update Failed";
            return RedirectToAction("index");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
        {
            var result = await planService.ToggleStatusAsync(id, ct);

            if (result == PlanServiceResult.Activated)
            {
                TempData[key: "SuccessMessage"] = "Plan Activated Successfully";
            }
            else if (result == PlanServiceResult.Deactivated)
            {
                TempData[key: "SuccessMessage"] = "Plan Deactivated Successfully";
            }
            else if (result == PlanServiceResult.HasActiveMembership)
            {
                TempData[key: "ErrorMessage"] = "Plan has active or upcoming memberships";
            }
            else if (result == PlanServiceResult.NotFound)
            {
                TempData[key: "ErrorMessage"] = "Plan not found";
            }
            else
            {
                TempData[key: "ErrorMessage"] = "Plan Status Update Failed";
            }

            return RedirectToAction("Index");
        }
    }
}
