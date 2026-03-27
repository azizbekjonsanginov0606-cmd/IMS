using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Create;

public class CreateStockAdjustmentRequest
{
    [Required]
    public int ProductId { get; set; }

    public int AdjustmentAmount { get; set; } 

    [Required(ErrorMessage = "Сабаб ҳатмӣ аст")]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    public DateTime? AdjustmentDate { get; set; }
}