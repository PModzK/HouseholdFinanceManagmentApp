using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.DTOs.FinancialAccount;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountAuthorizationService _authorizationService;

        public AccountService(ApplicationDbContext context, IAccountAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        public async Task<AccountDto> CreateAsync(CreateAccountDto dto, int userId)
        {
            if (await _context.Accounts.AnyAsync(x => x.Name == dto.Name))
                throw new Exception("Name already exists");

            var account = new FinancialAccount
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Accounts.Add(account);

            var accountUser = new AccountUser
            {
                UserId = userId,
                FinancialAccount = account,
                Role = AccountRole.Owner
            };

            _context.AccountUsers.Add(accountUser);

            await _context.SaveChangesAsync();

            return new AccountDto
            {
                Id = account.Id,
                Name = account.Name,
                Description = account.Description
            };
        }

        public async Task<IEnumerable<AccountDto>> GetAllAsync(int userId)
        {
            return await _context.AccountUsers
                .Where(au => au.UserId == userId)
                .Select(au => new AccountDto
                {
                    Id = au.FinancialAccount.Id,
                    Name = au.FinancialAccount.Name,
                    Description = au.FinancialAccount.Description
                })
                .ToListAsync();
        }

        public async Task<AccountDto?> GetByIdAsync(int accountId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId, _ => true);

            var account = await _context.Accounts.SingleOrDefaultAsync(x => x.Id == accountId);

            if (account is null)
                return null;

            return new AccountDto
            {
                Id = account.Id,
                Name = account.Name,
                Description = account.Description
            };
        }

        public async Task UpdateAsync(int accountId, UpdateAccountDto dto, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role == AccountRole.Administrator || role == AccountRole.Owner);

            var account = await _context.Accounts.SingleOrDefaultAsync(x => x.Id == accountId);

            if (account is null)
                throw new Exception("The account does not exist");

            account.Name = dto.Name;
            account.Description = dto.Description;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int accountId, int userId)
        {
            await _authorizationService.GetAuthorizedMemberAsync(accountId, userId,
                role => role == AccountRole.Owner);

            var account = await _context.Accounts.SingleOrDefaultAsync(x => x.Id == accountId);

            if (account is null)
                throw new Exception("The account does not exist");

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }
    }
}
