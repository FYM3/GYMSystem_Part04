using GYMSystem_Part04.Entites;

namespace GYMSystem_Part04.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);

    }
}
