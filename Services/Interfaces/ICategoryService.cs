using HousholdFinanceManegementApp.DTOs.Category;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateAsync(int accountId, int userId, CreateCategoryDto dto);

        Task<IEnumerable<CategoryDto>> GetAllAsync(int accountId);

        Task<CategoryDto?> GetByIdAsync(int accountId, int categoryId);

        Task UpdateAsync(int accountId, int userId, UpdateCategoryDto dto, int categoryId);

        Task DeleteAsync(int accountId, int userId, int categoryId);
    }
}
