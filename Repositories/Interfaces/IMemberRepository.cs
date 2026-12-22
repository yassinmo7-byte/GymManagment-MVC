using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellation = default);

        public Task<Member?> GetByIdWithCurrentOrUpcomingMemberhsipAsync (int id ,DateTime now ,CancellationToken cancellation = default);
    }
}
