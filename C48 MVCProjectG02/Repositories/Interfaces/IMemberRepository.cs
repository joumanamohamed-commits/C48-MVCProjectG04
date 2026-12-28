using C48_MVCProjectG02.Entities;

namespace C48_MVCProjectG02.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
    }
}
