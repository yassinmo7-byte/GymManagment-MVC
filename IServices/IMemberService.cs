using MVC_GYM_WEB.ViewModels;
namespace MVC_GYM_WEB.IServices
{
    public interface IMemberService
    {

        public Task<IEnumerable<MemberViewModel>> GetAllAsync( CancellationToken cancellationToken = default );
        public Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id , CancellationToken cancellation = default );




    }
}
