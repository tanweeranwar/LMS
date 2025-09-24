using LibraryManagementApi.Dtos;
using LibraryManagementApi.Utils;

namespace LibraryManagementApi.Services.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<BookListItemDto>> GetAsync(string? q, int page, int pageSize);
        Task<BookDetailDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(BookCreateDto dto);
        Task UpdateAsync(int id, BookUpdateDto dto);
        Task DeleteAsync(int id);
        Task<int> GetAvailabilityAsync(int id);
    }
}
