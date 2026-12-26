using MVC_GYM_WEB.Entities;
using System.Linq.Expressions;

namespace MVC_GYM_WEB.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellation = default);

        public Task<Member?> GetByIdWithCurrentOrUpcomingMemberhsipAsync (int id ,DateTime now ,CancellationToken cancellation = default);

        public Task<bool> AnyAsync(Expression<Func<Member,bool> > predicate , CancellationToken cancellation);
        public Task<int> AddAsync(Member member, CancellationToken cancellation);

        public Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken cancellation = default);


        public Task<int> UpdateAsync(CancellationToken cancellation);


        public Task<int> DeleteAsync (Member member,CancellationToken cancellation);
    }
}
