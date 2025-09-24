using LibraryManagementApi.Dtos;
using LibraryManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LibraryManagementApi.Auth.RoleNames;

namespace LibraryManagementApi.Controllers
{
    [ApiController]
    [Route(""api/[controller]"")]
    [Authorize(Roles = Librarian)]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _svc;
        public MembersController(IMemberService svc) { _svc = svc; }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _svc.GetAsync(q, page, pageSize));

        [HttpGet(""{id:int}"")]
        public async Task<IActionResult> GetById(int id)
        { var m = await _svc.GetByIdAsync(id); return m == null ? NotFound() : Ok(m); }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MemberCreateDto dto)
        { var id = await _svc.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id }, new { id }); }

        [HttpPut(""{id:int}"")]
        public async Task<IActionResult> Update(int id, [FromBody] MemberUpdateDto dto)
        { await _svc.UpdateAsync(id, dto); return NoContent(); }

        [HttpDelete(""{id:int}"")]
        public async Task<IActionResult> Deactivate(int id)
        { await _svc.DeactivateAsync(id); return NoContent(); }
    }
}
