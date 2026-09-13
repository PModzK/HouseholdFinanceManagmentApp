using HousholdFinanceManegementApp.Models;

namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IAccountAuthorizationService
    {
        Task<AccountUser> GetAuthorizedMemberAsync(int accountId, int userId, Func<AccountRole, bool> hasPermission);
    }
}
