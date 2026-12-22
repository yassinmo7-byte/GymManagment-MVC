using Microsoft.AspNetCore.Mvc;
using MVC_GYM_WEB.IServices;

namespace MVC_GYM_WEB.Controllers
{
    public class MemberController : Controller
    {

        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellation)
        {

            var members = await _memberService.GetAllAsync(cancellation);

            return View(members);

        }


        public async Task<IActionResult> Details ([FromRoute]int id,CancellationToken cancellation)
        {

            var membersDetailsVm = await _memberService.GetMemberDetailsWithPlanAsync(id, cancellation);

            if (membersDetailsVm is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                return View(membersDetailsVm);
            }


        } 
    }
}
