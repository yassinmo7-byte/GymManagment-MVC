using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.Entities;
using MVC_GYM_WEB.Repositories.Interfaces;

namespace MVC_GYM_WEB.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {

        private readonly GymDbContext _dbContext;


        public PlanRepository(GymDbContext dbContext) // Ask CLR to Inject object from GymDbContext
        {
            
            _dbContext = dbContext;
        }


        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {

           return await _dbContext.Plans.FindAsync(id, ct);
        }



        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {

                return await _dbContext.SaveChangesAsync(ct);

            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;

            }



        }
    }
}
