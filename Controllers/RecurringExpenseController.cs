using HousholdFinanceManegementApp.DTOs.RecurringExpense;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts/{accountId}/recurring-expenses")]
    public class RecurringExpensesController : ApiControllerBase
    {
        private readonly IRecurringExpenseService _recurringExpenseService;

        public RecurringExpensesController(IRecurringExpenseService recurringExpenseService)
        {
            _recurringExpenseService = recurringExpenseService;
        }

        [HttpPost]
        public async Task<ActionResult<RecurringExpenseDto>> Create(int accountId, CreateRecurringExpenseDto dto)
        {
            var userId = GetUserId();
            var recurringExpense = await _recurringExpenseService.CreateAsync(accountId, userId, dto);
            return CreatedAtAction(nameof(GetById), new { accountId, recurringExpenseId = recurringExpense.Id }, recurringExpense);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecurringExpenseDto>>> GetAll(int accountId)
        {
            var recurringExpenses = await _recurringExpenseService.GetAllAsync(accountId);
            return Ok(recurringExpenses);
        }

        [HttpGet("{recurringExpenseId}")]
        public async Task<ActionResult<RecurringExpenseDto>> GetById(int accountId, int recurringExpenseId)
        {
            var recurringExpense = await _recurringExpenseService.GetByIdAsync(accountId, recurringExpenseId);
            if (recurringExpense is null)
                return NotFound();

            return Ok(recurringExpense);
        }

        [HttpPut("{recurringExpenseId}")]
        public async Task<IActionResult> Update(int accountId, int recurringExpenseId, UpdateRecurringExpenseDto dto)
        {
            var userId = GetUserId();
            await _recurringExpenseService.UpdateAsync(accountId, recurringExpenseId, userId, dto);
            return NoContent();
        }

        [HttpDelete("{recurringExpenseId}")]
        public async Task<IActionResult> Delete(int accountId, int recurringExpenseId)
        {
            var userId = GetUserId();
            await _recurringExpenseService.DeleteAsync(accountId, recurringExpenseId, userId);
            return NoContent();
        }
    }
}
