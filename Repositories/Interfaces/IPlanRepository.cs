using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
