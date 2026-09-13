using HouseholdFinanceManagementApp.Data;
using HousholdFinanceManegementApp.Models;
using HousholdFinanceManegementApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HousholdFinanceManegementApp.Services
{
    public class AccountAuthorizationService : IAccountAuthorizationService
    {
        private readonly ApplicationDbContext _context;

        public AccountAuthorizationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AccountUser> GetAuthorizedMemberAsync(int accountId, int userId, Func<AccountRole, bool> hasPermission)
        {
            var member = await _context.AccountUsers
                .FirstOrDefaultAsync(u => u.FinancialAccountId == accountId && u.UserId == userId);

            if (member is null)
            {
                var accountExists = await _context.Accounts.AnyAsync(a => a.Id == accountId);
                throw accountExists
                    ? new Exception("User is not a member of this account")
                    : new Exception("The account does not exist");
            }

            if (!hasPermission(member.Role))
                throw new Exception("User does not have permission to perform this action");

            return member;
        }
    }
}
