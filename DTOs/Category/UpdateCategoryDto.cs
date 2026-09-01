namespace HousholdFinanceManegementApp.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Icon { get; set; }

        public string? Color { get; set; }

        public int? ParentCategoryId { get; set; }
    }
}
