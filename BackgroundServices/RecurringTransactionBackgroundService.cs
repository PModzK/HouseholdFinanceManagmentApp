using HousholdFinanceManegementApp.Services.Interfaces;

namespace HousholdFinanceManegementApp.BackgroundServices
{
    public class RecurringTransactionBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public RecurringTransactionBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromHours(24));

            do
            {
                using var scope = _serviceProvider.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IRecurringTransactionGenerationService>();
                await service.GenerateDueTransactionsAsync();
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
