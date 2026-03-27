namespace IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;

public class SaleDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
}