namespace IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;

public class LowStockProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
}
