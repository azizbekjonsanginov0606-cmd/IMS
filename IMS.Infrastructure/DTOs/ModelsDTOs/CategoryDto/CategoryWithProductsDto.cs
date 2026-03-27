using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;

namespace IMS.Infrastructure.DTOs.ModelsDTOs.CategoryDto;

public class CategoryWithProductsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<ProductShortDto> Products { get; set; } = new();
}