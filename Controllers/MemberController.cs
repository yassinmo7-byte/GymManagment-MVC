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



        [HttpGet]

        public async Task<IActionResult> Delete(int id, CancellationToken cancellation) { 
        
         var member = await _memberService.GetMemberDetailsWithPlanAsync(id, cancellation);

            if (member is null)
            {

                TempData["ErrorMessage"] = "Member Not Found ";


                return RedirectToAction(nameof(Index));

            }


            return View(member);


        }


        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute]int id, CancellationToken cancellation)
        {


            if (id <=0 )
            {
                TempData["ErrorMessage"] = "MemberId is InValid ";


                return RedirectToAction(nameof(Index));


            }

            var result = await _memberService.RemoveMemberAsync(id, cancellation);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successufully";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                TempData["ErrorMessage"] = "Member Was Failed to Deleted ";
                return RedirectToAction(nameof(Index));



            }

        }


    }
}
