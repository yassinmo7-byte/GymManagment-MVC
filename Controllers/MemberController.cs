using Microsoft.AspNetCore.Mvc;
using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.ViewModels;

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


        public IActionResult Create() { 
        
        
            return View();
        
        
        }



        [HttpPost]
        public async Task< IActionResult> Create(CreateMemberViewModel model , CancellationToken cancellation) {


            if (!ModelState.IsValid)
            {

                return View(model);
            }

            var result = await _memberService.CreateAsync(model, cancellation);
            if (!result)
            {
                ModelState.AddModelError("", "Member Cannot be Created");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Create Successufully";
            return  RedirectToAction(nameof(Index));

        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellation) {

            var memberUpdated = await _memberService.GetToUpdate(id, cancellation);
            if (memberUpdated is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));

            }

            return View(memberUpdated);
        
        
        
        
        }




        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model,CancellationToken cancellation)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            
            var result = await _memberService.UpdateMemberAsync(id, model, cancellation);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Updated";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Memebr");
                return View(model);
            }

        }



    }
}
