using Microsoft.EntityFrameworkCore;
using MVC_ASS2.Contexts;
using MVC_ASS2.Entites;
using MVC_ASS2.repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_ASS2.repositories.Classes
{
    public class MemberShipReprository : IMemberShipRepository
    {
        private readonly GymDbContext _context;

        public MemberShipReprository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default) => await _context.Memberships.AnyAsync(expression, ct);

        
    }
}
