namespace HousholdFinanceManegementApp.Services.Interfaces
{
    public interface IRecurringTransactionGenerationService
    {
        Task GenerateDueTransactionsAsync();
    }
}
