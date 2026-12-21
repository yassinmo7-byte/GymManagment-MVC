using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.Repositories.Classes;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.ViewModels;

namespace MVC_GYM_WEB.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            
            _planService = planService;
        }


        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var PlanViewModel = await _planService.GetAllAsync(ct);


            return View(PlanViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var updatePlanViewModel = await _planService.GetToUpdateAsync(id,ct);

            if (updatePlanViewModel is null)
            {

                TempData["ErrorMessage"] = "Plan Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(updatePlanViewModel);
        }



        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Edit(int id , UpdatePlanViewModel plan, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
            {
                return View(plan);
            }


            var result = await _planService.UpdateAsync(id, plan, ct);

            if (result)
            {


                TempData["SuccessMessage"] = "Plan Updated Succssfully";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Edit Plan");
                return View(plan);
            }



        }



        public async Task<IActionResult> ToggleStatus(int id,CancellationToken cancellation)
        {


            var result = await _planService.ToggleActivationAsync(id,cancellation);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Updated Succssfully";
             //   return RedirectToAction(nameof(Index));

            }
            else
            {
            TempData["ErrorMessage"] = "Plan Status Cannot be Updated";
           // return RedirectToAction(nameof(Index));
                
            }
            return RedirectToAction(nameof(Index));

        }

    }
}
