using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.Category;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, int userId, int accountId)
        {
            var account = await _context.Accounts.SingleOrDefaultAsync(x => x.Id == accountId);

            if (account is null)
            {
                throw new Exception("The account does not exist");
            }

            var user = account.Users.FirstOrDefault(u => u.UserId == userId);


            if (user is null || user.Role != AccountRole.Administrator || user.Role != AccountRole.Owner)
            {
                throw new Exception("User cannot update this account");
            }

            var category = new Category
            {
                Name = dto.Name,
                Icon = dto.Icon,
                Color = dto.Color,
                FinancialAccountId = account.Id,
                ParentCategoryId = dto.ParentCategoryId,
            };

            if (dto.ParentCategoryId is not null)
            {
                var parentCategory = await _context.Categories.SingleOrDefaultAsync(c => c.Id == dto.ParentCategoryId);
                if (parentCategory is null)
                {
                    throw new Exception("Selected parent category does not exist");
                }

                parentCategory.Subcategories.Add(category);
            }

            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color,
                Icon = category.Icon,
                ParentCategoryId = category.Id,
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync(int userId, int accountId)
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryDto?> GetByIdAsync(int accountId, int userId, int categoryId)
        {
            var category = await _context.Categories
                .SingleOrDefaultAsync(c =>
                    c.Id == categoryId &&
                    c.FinancialAccountId == accountId);

            if (category is null)
            {
                throw new Exception("The category does not exist");
            }

            return new CategoryDto
            {
                Name = category.Name
            };
        }

        public async Task UpdateAsync(int accountId, int userId, UpdateCategoryDto dto, int categoryId)
        {
            var accountUser = await _context.AccountUsers
                .SingleOrDefaultAsync(x =>
                    x.UserId == userId &&
                    x.FinancialAccountId == accountId);

            if (accountUser == null ||
                (accountUser.Role != AccountRole.Owner &&
                 accountUser.Role != AccountRole.Administrator))
            {
                throw new Exception("You do not have permission.");
            }


            var category = await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.Subcategories)
                .SingleOrDefaultAsync(c =>
                    c.Id == categoryId &&
                    c.FinancialAccountId == accountId);

            if (category is null)
            {
                throw new Exception("The category does not exist");
            }

            category.Name = dto.Name;
            category.Color = dto.Color;
            category.Icon = dto.Icon;

            if (category.ParentCategoryId != dto.ParentCategoryId)
            {
                if (dto.ParentCategoryId == category.Id)
                    throw new Exception("Category cannot be its own parent.");

                Category? newParent = null;

                if (dto.ParentCategoryId.HasValue)
                {
                    newParent = account.Categories
                        .FirstOrDefault(c => c.Id == dto.ParentCategoryId);

                    if (newParent == null)
                        throw new Exception("Parent category not found.");

                    var current = newParent;

                    while (current != null)
                    {
                        if (current.Id == category.Id)
                            throw new Exception("Circular category hierarchy.");

                        current = current.ParentCategory;
                    }
                }
                category.ParentCategoryId = dto.ParentCategoryId;
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int userId, int categoryId)
        {
            var account = await _context.Accounts.SingleOrDefaultAsync(x => x.Id == accountId);

            if (account is null)
            {
                throw new Exception("The account does not exist");
            }

            var user = account.Users.FirstOrDefault(u => u.UserId == userId);

            if (user is null || (user.Role != AccountRole.Administrator && user.Role != AccountRole.Owner))
            {
                throw new Exception("User cannot delete this category");
            }

            var category = account.Categories.FirstOrDefault(c => c.Id == categoryId);

            if (category is null)
            {
                throw new Exception("The category does not exist");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
