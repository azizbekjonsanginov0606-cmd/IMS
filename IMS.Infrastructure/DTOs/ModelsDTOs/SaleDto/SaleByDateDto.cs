namespace IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;

public class SaleByDateDto
{
    public int SaleId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
}