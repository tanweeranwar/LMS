using LibraryManagementApi.Dtos;
using LibraryManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LibraryManagementApi.Auth.RoleNames;

namespace LibraryManagementApi.Controllers
{
    [ApiController]
    [Route(""api/[controller]"")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _svc;
        public BooksController(IBookService svc) { _svc = svc; }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _svc.GetAsync(q, page, pageSize));

        [HttpGet(""{id:int}"")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _svc.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        [Authorize(Roles = Librarian)]
        public async Task<IActionResult> Create([FromBody] BookCreateDto dto)
        {
            var id = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut(""{id:int}"")]
        [Authorize(Roles = Librarian)]
        public async Task<IActionResult> Update(int id, [FromBody] BookUpdateDto dto)
        { await _svc.UpdateAsync(id, dto); return NoContent(); }

        [HttpDelete(""{id:int}"")]
        [Authorize(Roles = Librarian)]
        public async Task<IActionResult> Delete(int id)
        { await _svc.DeleteAsync(id); return NoContent(); }

        [HttpGet(""{id:int}/availability"")]
        [AllowAnonymous]
        public async Task<IActionResult> Availability(int id)
        { return Ok(new { available = await _svc.GetAvailabilityAsync(id) }); }
    }
}
