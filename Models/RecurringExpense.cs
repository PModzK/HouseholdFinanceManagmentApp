namespace HousholdFinanceManegementApp.Models
{
    public class RecurringExpense : RecurringTransaction
    {
        public override Transaction CreateTransactionInstance() => new Expense();
    }
}
