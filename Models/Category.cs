namespace HousholdFinanceManegementApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Icon { get; set; }

        public string? Color { get; set; }

        // Relation with Account
        public int FinancialAccountId { get; set; }
        public FinancialAccount FinancialAccount { get; set; } = null!;

        // Child -> parent relation
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        // Parent -> child relation
        public ICollection<Category> Subcategories { get; set; } = [];

        public ICollection<BudgetCategory> Budgets { get; set; } = [];
    }
}
