using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync (int id,CancellationToken ct = default);

        Task<int> UpdateAsync( CancellationToken ct = default);

    }
}
