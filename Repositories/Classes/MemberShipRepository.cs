using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.Repositories.Interfaces;
using System.Linq.Expressions;



namespace MVC_GYM_WEB.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository

    {

        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext) { 
        
        _dbContext = dbContext;
        
        }


        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {

            return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
