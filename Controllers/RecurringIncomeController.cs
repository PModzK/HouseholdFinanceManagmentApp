using HousholdFinanceManegementApp.DTOs.RecurringIncome;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts/{accountId}/recurring-incomes")]
    public class RecurringIncomesController : ApiControllerBase
    {
        private readonly IRecurringIncomeService _recurringIncomeService;

        public RecurringIncomesController(IRecurringIncomeService recurringIncomeService)
        {
            _recurringIncomeService = recurringIncomeService;
        }

        [HttpPost]
        public async Task<ActionResult<RecurringIncomeDto>> Create(int accountId, CreateRecurringIncomeDto dto)
        {
            var userId = GetUserId();
            var recurringIncome = await _recurringIncomeService.CreateAsync(accountId, userId, dto);
            return CreatedAtAction(nameof(GetById), new { accountId, recurringIncomeId = recurringIncome.Id }, recurringIncome);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecurringIncomeDto>>> GetAll(int accountId)
        {
            var recurringIncomes = await _recurringIncomeService.GetAllAsync(accountId);
            return Ok(recurringIncomes);
        }

        [HttpGet("{recurringIncomeId}")]
        public async Task<ActionResult<RecurringIncomeDto>> GetById(int accountId, int recurringIncomeId)
        {
            var recurringIncome = await _recurringIncomeService.GetByIdAsync(accountId, recurringIncomeId);
            if (recurringIncome is null)
                return NotFound();

            return Ok(recurringIncome);
        }

        [HttpPut("{recurringIncomeId}")]
        public async Task<IActionResult> Update(int accountId, int recurringIncomeId, UpdateRecurringIncomeDto dto)
        {
            var userId = GetUserId();
            await _recurringIncomeService.UpdateAsync(accountId, recurringIncomeId, userId, dto);
            return NoContent();
        }

        [HttpDelete("{recurringIncomeId}")]
        public async Task<IActionResult> Delete(int accountId, int recurringIncomeId)
        {
            var userId = GetUserId();
            await _recurringIncomeService.DeleteAsync(accountId, recurringIncomeId, userId);
            return NoContent();
        }
    }
}
