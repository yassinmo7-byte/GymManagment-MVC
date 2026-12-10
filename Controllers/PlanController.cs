using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;

namespace MVC_GYM_WEB.Controllers
{
    public class PlanController : Controller
    {

        private readonly GymDbContext dbContext = new GymDbContext();

        public async  Task<IActionResult> Index()
        {
            
            var plans = await dbContext.Plans.ToListAsync();



            return View(plans);
        }
    }
}
