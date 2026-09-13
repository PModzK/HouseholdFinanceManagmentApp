using HousholdFinanceManegementApp.DTOs.Income;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts/{accountId}/incomes")]
    public class IncomesController : ApiControllerBase
    {
        private readonly IIncomeService _incomeService;

        public IncomesController(IIncomeService incomeService)
        {
            _incomeService = incomeService;
        }

        [HttpPost]
        public async Task<ActionResult<IncomeDto>> Create(int accountId, CreateIncomeDto dto)
        {
            var userId = GetUserId();
            var income = await _incomeService.CreateAsync(accountId, userId, dto);
            return CreatedAtAction(nameof(GetById), new { accountId, incomeId = income.Id }, income);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncomeDto>>> GetAll(int accountId)
        {
            var incomes = await _incomeService.GetAllAsync(accountId);
            return Ok(incomes);
        }

        [HttpGet("{incomeId}")]
        public async Task<ActionResult<IncomeDto>> GetById(int accountId, int incomeId)
        {
            var income = await _incomeService.GetByIdAsync(accountId, incomeId);
            if (income is null)
                return NotFound();

            return Ok(income);
        }

        [HttpPut("{incomeId}")]
        public async Task<IActionResult> Update(int accountId, int incomeId, UpdateIncomeDto dto)
        {
            var userId = GetUserId();
            await _incomeService.UpdateAsync(accountId, incomeId, userId, dto);
            return NoContent();
        }

        [HttpDelete("{incomeId}")]
        public async Task<IActionResult> Delete(int accountId, int incomeId)
        {
            var userId = GetUserId();
            await _incomeService.DeleteAsync(accountId, incomeId, userId);
            return NoContent();
        }
    }
}
