using HousholdFinanceManegementApp.DTOs.Category;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace HousholdFinanceManegementApp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/accounts/{accountId}/categories")]
    public class CategoryController : ApiControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto, int accountId)
        {
            var category = await _categoryService.CreateAsync(accountId, GetUserId(), dto);

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(int accountId)
        {
            return Ok(await _categoryService.GetAllAsync(accountId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id, int accountId)
        {
            var category = await _categoryService.GetByIdAsync(accountId, id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryDto dto, int accountId)
        {
            await _categoryService.UpdateAsync(accountId, GetUserId(), dto, id);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, int accountId)
        {
            await _categoryService.DeleteAsync(accountId, GetUserId(), id);

            return NoContent();
        }
    }
}
