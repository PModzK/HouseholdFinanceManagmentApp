namespace HousholdFinanceManegementApp.Models
{
    public class RecurringIncome : RecurringTransaction
    {
        public override Transaction CreateTransactionInstance() => new Income();
    }
}
