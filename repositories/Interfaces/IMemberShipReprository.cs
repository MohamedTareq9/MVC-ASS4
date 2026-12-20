using MVC_ASS2.Entites;
using System.Linq.Expressions;

namespace MVC_ASS2.repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression,CancellationToken ct=default);
    }
}
