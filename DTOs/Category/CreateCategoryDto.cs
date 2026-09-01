namespace HousholdFinanceManegementApp.DTOs.Category
{
    public class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Color { get; set; }

        public string? Icon { get; set; }

        public int? ParentCategoryId { get; set; }
    }
}
