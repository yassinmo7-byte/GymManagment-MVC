using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Repositories.Classes;
using MVC_GYM_WEB.Repositories.Interfaces;

namespace MVC_GYM_WEB.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
            
        {
            
            _planRepository = planRepository;
        }

        public async  Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }
    }
}
