using System.ComponentModel.DataAnnotations;

namespace IMS.Domain.Models;

public class StockAdjustments
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    [Required]
    public int AdjustmentAmount { get; set; }
    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
    [Required]
    public DateTime AdjustmentDate { get; set; }



    public Products Products { get; set; } = null!;
}
