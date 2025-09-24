using LibraryManagementApi.Dtos;
using LibraryManagementApi.Utils;

namespace LibraryManagementApi.Services.Interfaces
{
    public interface IMemberService
    {
        Task<PagedResult<MemberListItemDto>> GetAsync(string? q, int page, int pageSize);
        Task<MemberDetailDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(MemberCreateDto dto);
        Task UpdateAsync(int id, MemberUpdateDto dto);
        Task DeactivateAsync(int id);
    }
}
