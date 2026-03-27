using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Update;

public class UpdateStockAdjustmentRequest
{
    [Required]
    public int ProductId { get; set; }

    public int AdjustmentAmount { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    public DateTime AdjustmentDate { get; set; }
}
