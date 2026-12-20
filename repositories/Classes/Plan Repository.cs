using MVC_ASS2.Contexts;
using MVC_ASS2.Entites;
using MVC_ASS2.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MVC_ASS2.repositories.Classes
{

    public class Plan_Repository : IplanRepository
    {
        private readonly GymDbContext _context;

        public Plan_Repository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plans>> GetAllPlansAsync(
            CancellationToken ct = default)
        {
            return await _context.Plans.ToListAsync(ct);
        }
        public async Task<Plans?> GetPlanById(int id, CancellationToken ct = default) => await _context.Plans.FindAsync(new object?[] { id }, ct);

        public async Task<int> UpdatePlanAsync(Plans Updatedplan, CancellationToken ct = default)
        {
            //_context.Plan.Update(Updatedplan);
            try
            {
                var result = await _context.SaveChangesAsync(ct);
                return result;
            }

            catch (DbUpdateException ex)
            {
                throw new Exception("An error occurred while updating the plan.", ex);
                
            }
            

        }
    }
}
