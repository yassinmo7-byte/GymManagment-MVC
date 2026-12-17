using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.Repositories.Classes;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.ViewModels;

namespace MVC_GYM_WEB.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)

        {

            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {



            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {

                return RedirectToAction(nameof(Index));
            }

            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now);
            if (flag)
            {
                return RedirectToAction(nameof(Index));

            }


            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {

                return RedirectToAction(nameof(Index));
            }

            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (flag)
            {
                return RedirectToAction(nameof(Index));


            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;


            var result = await _planRepository.UpdateAsync(ct);


            if (result > 0)
            {


                return RedirectToAction(nameof(Index));

            }


            ModelState.AddModelError(string.Empty,"Failed To Edit Plan");
            return View(plan);
        }



    }
}
