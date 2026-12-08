using GYMSystem_Part04.Entites;
using GYMSystem_Part04.ViewModels.Member;

namespace GYMSystem_Part04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
