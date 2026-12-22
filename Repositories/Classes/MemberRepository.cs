using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.Repositories.Interfaces;

namespace MVC_GYM_WEB.Repositories.Classes
{
    public class MemberRepository : IMemberRepository

    {

        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            
            _dbContext= dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken cancellation = default)
        {
            var member= await _dbContext.Members.AsNoTracking().ToListAsync(cancellation);
            return member;
        }

        public async Task<Member?> GetByIdWithCurrentOrUpcomingMemberhsipAsync(int id,DateTime now , CancellationToken cancellation = default)
        {

            var memberWithPlanDetails = await _dbContext.Members
                .Include(x => x.MemberSubscriptions.Where(ms => ms.MemberId == id && ms.EndDate > now)
                .OrderBy(x => x.StartDate).Take(1))
                .ThenInclude(x=> x.Plan)
                .FirstOrDefaultAsync(x=> x.Id== id);

            return memberWithPlanDetails;
                

        }
    }

}
