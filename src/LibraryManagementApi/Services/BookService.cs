using AutoMapper;
using LibraryManagementApi.Data;
using LibraryManagementApi.Domain;
using LibraryManagementApi.Dtos;
using LibraryManagementApi.Services.Interfaces;
using LibraryManagementApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _ctx;

        public BookService(LibraryContext ctx) { _ctx = ctx; }

        public async Task<PagedResult<BookListItemDto>> GetAsync(string? q, int page, int pageSize)
        {
            var query = _ctx.Books.Include(b => b.Authors).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(q) ||
                    b.Isbn.ToLower().Contains(q) ||
                    b.Authors.Any(a => ($"{a.FirstName} {a.LastName}").ToLower().Contains(q)));
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookListItemDto(b.Id, b.Isbn, b.Title, b.AvailableCopies))
                .ToListAsync();

            return new PagedResult<BookListItemDto> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
        }

        public async Task<BookDetailDto?> GetByIdAsync(int id)
        {
            var book = await _ctx.Books.Include(b => b.Authors).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return null;
            return new BookDetailDto(book.Id, book.Isbn, book.Title, book.PublishedOn, book.TotalCopies, book.AvailableCopies, book.Authors.Select(a => $""{a.FirstName} {a.LastName}"").ToList());
        }

        public async Task<int> CreateAsync(BookCreateDto dto)
        {
            var authors = dto.AuthorIds != null ? await _ctx.Authors.Where(a => dto.AuthorIds.Contains(a.Id)).ToListAsync() : new List<Author>();
            var book = new Book { Isbn = dto.Isbn, Title = dto.Title, PublishedOn = dto.PublishedOn, TotalCopies = dto.TotalCopies, AvailableCopies = dto.TotalCopies, Authors = authors };
            _ctx.Books.Add(book);
            await _ctx.SaveChangesAsync();
            return book.Id;
        }

        public async Task UpdateAsync(int id, BookUpdateDto dto)
        {
            var book = await _ctx.Books.Include(b => b.Authors).FirstOrDefaultAsync(b => b.Id == id) ?? throw new KeyNotFoundException("Book not found");
            book.Title = dto.Title; book.PublishedOn = dto.PublishedOn; book.TotalCopies = dto.TotalCopies;
            if (dto.AuthorIds != null)
            {
                var authors = await _ctx.Authors.Where(a => dto.AuthorIds.Contains(a.Id)).ToListAsync();
                book.Authors = authors;
            }
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _ctx.Books.FindAsync(id) ?? throw new KeyNotFoundException("Book not found");
            _ctx.Books.Remove(book);
            await _ctx.SaveChangesAsync();
        }

        public async Task<int> GetAvailabilityAsync(int id)
        {
            var book = await _ctx.Books.FindAsync(id) ?? throw new KeyNotFoundException("Book not found");
            return book.AvailableCopies;
        }
    }
}
