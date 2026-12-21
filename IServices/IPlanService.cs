using MVC_GYM_WEB.ViewModels;

namespace MVC_GYM_WEB.IServices
{
    public interface IPlanService
    {

        public  Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellation);
        public  Task<UpdatePlanViewModel> GetToUpdateAsync(int id, CancellationToken cancellation);

        public Task<bool> UpdateAsync(int id, UpdatePlanViewModel plan, CancellationToken cancellation);

        public Task<bool> ToggleActivationAsync(int id, CancellationToken cancellation);

        public Task<bool> HasMemberShipActivation(int id, CancellationToken cancellation);





    }
}
