using GYMSystem_Part04.Context;
using GYMSystem_Part04.Entites;
using GYMSystem_Part04.Repositories;
using GYMSystem_Part04.Repositories.Classes;
using GYMSystem_Part04.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GYMSystem_Part04.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public PlanController(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            this.planRepository = planRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public async Task<IActionResult> Index()
        {
            var Plans = await planRepository.GetAllPlansAsync();

            var PlanVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });

            return View(PlanVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
                // Error Message
                return RedirectToAction("Index");

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return RedirectToAction("Index");

            EditPlanViewModel planViewModel = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };

            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var palnDB = await planRepository.GetPlanByIdAsync(Id, ct);

            if (palnDB == null || !palnDB.IsActive)
                // Error Message
                return RedirectToAction("Index");

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return RedirectToAction("Index");

            palnDB.Price = plan.Price;
            palnDB.Description = plan.Description;
            palnDB.DurationDays = plan.DurationDays;
            palnDB.UpdatedAt = DateTime.Now;

            var result = await planRepository.UpdateAsync(ct);

            if (result > 0)
                // Success Message
                return RedirectToAction("Index");

            ModelState.AddModelError(string.Empty, "An error occurred while updating the plan. Please try again.");

            return View(plan);
        }
    }
}
