using MVC_ASS2.Entites;

namespace MVC_ASS2.repositories.Interfaces
{
    public interface IplanRepository
    {
        Task <IEnumerable<Plans>>GetAllPlansAsync(CancellationToken ct= default);
        Task<Plans?> GetPlanById(int id, CancellationToken ct = default);
        Task<int>  UpdatePlanAsync(Plans Updatedplan, CancellationToken ct = default);


    }
}
