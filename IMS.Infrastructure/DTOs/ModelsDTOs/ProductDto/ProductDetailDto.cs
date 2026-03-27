using IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;

namespace IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;

public class ProductDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public List<SaleShortDto> Sales { get; set; } = new();
    public List<AdjustmentShortDto> Adjustments { get; set; } = new();
}
