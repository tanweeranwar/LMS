using LibraryManagementApi.Domain;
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
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _svc;
        public LoansController(ILoanService svc) { _svc = svc; }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? memberId, [FromQuery] int? bookId, [FromQuery] LoanStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _svc.GetAsync(memberId, bookId, status, page, pageSize));

        [HttpPost(""issue"")]
        public async Task<IActionResult> Issue([FromBody] IssueRequestDto dto)
        { var id = await _svc.IssueAsync(dto); return Created($""/api/loans/{id}"", new { id }); }

        [HttpPost(""{id:int}/return"")]
        public async Task<IActionResult> Return(int id)
        { await _svc.ReturnAsync(id); return NoContent(); }

        [HttpPost(""{id:int}/renew"")]
        public async Task<IActionResult> Renew(int id, [FromQuery] int extraDays = 7)
        { await _svc.RenewAsync(id, extraDays); return NoContent(); }
    }
}
