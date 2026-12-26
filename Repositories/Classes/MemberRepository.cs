using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.Repositories.Interfaces;
using System.Linq.Expressions;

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


        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken cancellation)
        => await _dbContext.Members.AnyAsync(predicate, cancellation);


        public async Task<int> AddAsync(Member member, CancellationToken cancellation)
        {
            try
            {
                await _dbContext.Members.AddAsync(member, cancellation);
                return await _dbContext.SaveChangesAsync(cancellation);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }


        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member,bool>> predicate ,bool tracking = false , CancellationToken cancellation = default)
        {

            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, cancellation) : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, cancellation));


        }


        public async Task<int> UpdateAsync(CancellationToken cancellation = default)
        {
            return await SaveAsync(cancellation);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken cancellation = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(cancellation);
        }

        private async Task<int> SaveAsync(CancellationToken cancellation)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellation);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

    }

}
