using C48_MVCProjectG02.ViewModels.Members;

namespace C48_MVCProjectG02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    }
}

