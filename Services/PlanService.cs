
using Microsoft.AspNetCore.Mvc;
using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.Repositories.Classes;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.ViewModels;

namespace MVC_GYM_WEB.Services
{
    public class PlanService : IPlanService
    {


        private readonly IMemberShipRepository _memberShipRepository;

      

        private readonly IPlanRepository _planRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllAsync (CancellationToken cancellation)
        {




         var plans = await _planRepository.GetAllAsync();


            var PlanViewModel = plans.Select(p => new PlanViewModel
            {

                Id = p.Id,
                PlanName = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }



            );


            return PlanViewModel;
        }


        public async Task<UpdatePlanViewModel> GetToUpdateAsync(int id , CancellationToken cancellation)
        {



            var plan = await _planRepository.GetByIdAsync(id, cancellation);

            if (plan is null || !plan.IsActive)
              return null;
            
                
            

            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (flag)
            {
                return null;

            }


            var updatePlanViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                Price = plan.Price,
            };

            return updatePlanViewModel;

        }





        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel plan,CancellationToken cancellation)
        {



            var planFromDb = await _planRepository.GetByIdAsync(id, cancellation);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                return false;
                
            }

            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (flag)
            {
                return false;

            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;


            var result = await _planRepository.UpdateAsync(cancellation);

            if (result > 0)
            {

                return true;
            }
            else
            {
                return false;
            }


        }


        [HttpPost]
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken cancellation)
        {


            var plan = await _planRepository.GetByIdAsync(id, cancellation);

            if (plan is null || await HasMemberShipActivation(id,cancellation))
            {


                return false;
            }

            plan.IsActive = !plan.IsActive;

            return await _planRepository.UpdateAsync(cancellation) > 0;


        }






        public async Task<bool> HasMemberShipActivation (int id , CancellationToken cancellation)
        {


            return await _memberShipRepository.AnyAsync(m=> m.PlanId == id && m.EndDate > DateTime.Now);
        }

    }
}
