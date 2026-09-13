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
        private readonly IAccountAuthorizationService _authorizationService;

        public CategoryService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<CategoryDto> CreateAsync(int accountId, int userId, CreateCategoryDto dto)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role == AccountRole.Administrator || role == AccountRole.Owner);

            var category = new Category
            {
                Name = dto.Name,
                Icon = dto.Icon,
                Color = dto.Color,
                FinancialAccountId = accountId,
                ParentCategoryId = dto.ParentCategoryId
            };

            if (dto.ParentCategoryId is not null)
            {
                var parentCategory = await _context.Categories
                    .SingleOrDefaultAsync(c => c.Id == dto.ParentCategoryId && c.FinancialAccountId == accountId);

                if (parentCategory is null)
                    throw new Exception("Selected parent category does not exist");
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color,
                Icon = category.Icon,
                ParentCategoryId = category.ParentCategoryId
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync(int accountId)
        {
            return await _context.Categories
                .Where(c => c.FinancialAccountId == accountId)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Color = c.Color,
                    Icon = c.Icon,
                    ParentCategoryId = c.ParentCategoryId
                })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetByIdAsync(int accountId, int categoryId)
        {
            var category = await _context.Categories
                .SingleOrDefaultAsync(c =>
                    c.Id == categoryId &&
                    c.FinancialAccountId == accountId);

            if (category is null)
                return null;

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Color = category.Color,
                Icon = category.Icon,
                ParentCategoryId = category.ParentCategoryId
            };
        }

        public async Task UpdateAsync(int accountId, int userId, UpdateCategoryDto dto, int categoryId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role == AccountRole.Administrator || role == AccountRole.Owner);

            var category = await _context.Categories
                .SingleOrDefaultAsync(c => c.Id == categoryId && c.FinancialAccountId == accountId);

            if (category is null)
                throw new Exception("The category does not exist");

            category.Name = dto.Name;
            category.Color = dto.Color;
            category.Icon = dto.Icon;

            if (category.ParentCategoryId != dto.ParentCategoryId)
            {
                if (dto.ParentCategoryId == category.Id)
                    throw new Exception("Category cannot be its own parent.");

                if (dto.ParentCategoryId.HasValue)
                {
                    var allCategories = await _context.Categories
                        .Where(c => c.FinancialAccountId == accountId)
                        .ToDictionaryAsync(c => c.Id);

                    if (!allCategories.TryGetValue(dto.ParentCategoryId.Value, out var newParent))
                        throw new Exception("Parent category not found.");

                    int? currentId = newParent.Id;
                    while (currentId.HasValue)
                    {
                        if (currentId.Value == category.Id)
                            throw new Exception("Circular category hierarchy.");

                        currentId = allCategories.TryGetValue(currentId.Value, out var currentCat)
                            ? currentCat.ParentCategoryId
                            : null;
                    }
                }

                category.ParentCategoryId = dto.ParentCategoryId;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int categoryId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role == AccountRole.Administrator || role == AccountRole.Owner);

            var category = await _context.Categories
                .SingleOrDefaultAsync(c => c.Id == categoryId && c.FinancialAccountId == accountId);

            if (category is null)
                throw new Exception("The category does not exist");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
