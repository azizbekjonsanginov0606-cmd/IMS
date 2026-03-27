namespace IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;

public class AdjustmentShortDto
{
    public DateTime AdjustmentDate { get; set; }
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
}
