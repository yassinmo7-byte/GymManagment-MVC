using MVC_GYM_WEB.ViewModels;
namespace MVC_GYM_WEB.IServices
{
    public interface IMemberService
    {

        public Task<IEnumerable<MemberViewModel>> GetAllAsync( CancellationToken cancellationToken = default );
        public Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id , CancellationToken cancellation = default );


        public Task<bool> CreateAsync(CreateMemberViewModel model, CancellationToken cancellationToken );
        public Task<UpdateMemberViewModel> GetToUpdate(int id, CancellationToken cancellation);


        Task<bool> UpdateMemberAsync (int id , UpdateMemberViewModel model, CancellationToken cancellationToken );

        Task<bool> RemoveMemberAsync (int id , CancellationToken cancellationToken );



    }
}
