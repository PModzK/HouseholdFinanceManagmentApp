using HousholdFinanceManegementApp.DTOs.Category;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto, int userId, int accountId);

        Task<IEnumerable<CategoryDto>> GetAllAsync(int userId, int accountId);

        Task<CategoryDto?> GetByIdAsync(int accountId, int userId, int categoryId);

        Task UpdateAsync(int accountId, int userId, UpdateCategoryDto dto, int categoryId);

        Task DeleteAsync(int accountId, int userId, int categoryId);
    }
}
