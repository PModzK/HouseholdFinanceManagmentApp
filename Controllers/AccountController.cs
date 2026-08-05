using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost]
        public async Task<ActionResult<AccountDto>> Create(CreateAccountDto dto)
        {
            var account = await _accountService.CreateAsync(dto, GetUserId());

            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll()
        {
            return Ok(await _accountService.GetAllAsync(GetUserId()));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AccountDto>> GetById(int id)
        {
            var account = await _accountService.GetByIdAsync(id, GetUserId());

            if (account == null)
                return NotFound();

            return Ok(account);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAccountDto dto)
        {
            await _accountService.UpdateAsync(id, dto, GetUserId());

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _accountService.DeleteAsync(id, GetUserId());

            return NoContent();
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
