using LibraryManagementApi.Data;
using LibraryManagementApi.Domain;
using LibraryManagementApi.Dtos;
using LibraryManagementApi.Services.Interfaces;
using LibraryManagementApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryContext _ctx;
        public MemberService(LibraryContext ctx) { _ctx = ctx; }

        public async Task<PagedResult<MemberListItemDto>> GetAsync(string? q, int page, int pageSize)
        {
            var query = _ctx.Members.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();
                query = query.Where(m => m.MembershipNo.ToLower().Contains(q) || m.FirstName.ToLower().Contains(q) || m.LastName.ToLower().Contains(q));
            }
            var total = await query.CountAsync();
            var items = await query.OrderBy(m => m.MembershipNo)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(m => new MemberListItemDto(m.Id, m.MembershipNo, m.FirstName + " " + m.LastName, m.IsActive)).ToListAsync();
            return new PagedResult<MemberListItemDto> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
        }

        public async Task<MemberDetailDto?> GetByIdAsync(int id)
        {
            var m = await _ctx.Members.FindAsync(id);
            return m == null ? null : new MemberDetailDto(m.Id, m.MembershipNo, m.FirstName, m.LastName, m.Email, m.Phone, m.JoinedOn, m.IsActive);
        }

        public async Task<int> CreateAsync(MemberCreateDto dto)
        {
            var m = new Member { MembershipNo = dto.MembershipNo, FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, Phone = dto.Phone };
            _ctx.Members.Add(m);
            await _ctx.SaveChangesAsync();
            return m.Id;
        }

        public async Task UpdateAsync(int id, MemberUpdateDto dto)
        {
            var m = await _ctx.Members.FindAsync(id) ?? throw new KeyNotFoundException("Member not found");
            m.FirstName = dto.FirstName; m.LastName = dto.LastName; m.Email = dto.Email; m.Phone = dto.Phone; m.IsActive = dto.IsActive; m.UpdatedAt = DateTime.UtcNow;
            await _ctx.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var m = await _ctx.Members.FindAsync(id) ?? throw new KeyNotFoundException("Member not found");
            m.IsActive = false; m.UpdatedAt = DateTime.UtcNow;
            await _ctx.SaveChangesAsync();
        }
    }
}
