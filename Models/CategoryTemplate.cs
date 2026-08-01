namespace HousholdFinanceManegementApp.Models
{
    public static class CategoryTemplate
    {
        public static IEnumerable<Category> Create(int accountId)
        {
            return
            [
                new Category
            {
                Name = "Jedzenie",
                Color = "#4CAF50",
                Icon = "restaurant",
                FinancialAccountId = accountId
            },
            new Category
            {
                Name = "Transport",
                Color = "#2196F3",
                Icon = "directions_car",
                FinancialAccountId = accountId
            },
            new Category
            {
                Name = "Rozrywka",
                Color = "#9C27B0",
                Icon = "sports_esports",
                FinancialAccountId = accountId
            }
            ];
        }
    }
}
