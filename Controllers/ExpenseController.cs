using HousholdFinanceManegementApp.DTOs.Expense;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts/{accountId}/expenses")]
    public class ExpensesController : ApiControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpPost]
        public async Task<ActionResult<ExpenseDto>> Create(int accountId, CreateExpenseDto dto)
        {
            var userId = GetUserId();
            var expense = await _expenseService.CreateAsync(accountId, userId, dto);
            return CreatedAtAction(nameof(GetById), new { accountId, expenseId = expense.Id }, expense);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetAll(int accountId)
        {
            var expenses = await _expenseService.GetAllAsync(accountId);
            return Ok(expenses);
        }

        [HttpGet("{expenseId}")]
        public async Task<ActionResult<ExpenseDto>> GetById(int accountId, int expenseId)
        {
            var expense = await _expenseService.GetByIdAsync(accountId, expenseId);
            if (expense is null)
                return NotFound();

            return Ok(expense);
        }

        [HttpPut("{expenseId}")]
        public async Task<IActionResult> Update(int accountId, int expenseId, UpdateExpenseDto dto)
        {
            var userId = GetUserId();
            await _expenseService.UpdateAsync(accountId, expenseId, userId, dto);
            return NoContent();
        }

        [HttpDelete("{expenseId}")]
        public async Task<IActionResult> Delete(int accountId, int expenseId)
        {
            var userId = GetUserId();
            await _expenseService.DeleteAsync(accountId, expenseId, userId);
            return NoContent();
        }
    }
}
