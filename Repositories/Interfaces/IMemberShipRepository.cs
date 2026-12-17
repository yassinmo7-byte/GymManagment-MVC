
using MVC_GYM_WEB.Entities;
using System.Linq.Expressions;



namespace MVC_GYM_WEB.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
