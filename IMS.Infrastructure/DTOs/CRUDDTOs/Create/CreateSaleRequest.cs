using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Create;

public class CreateSaleRequest
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Миқдор ҳадди ақал 1 бошад")]
    public int QuantitySold { get; set; }

    public DateTime? SaleDate { get; set; }
}
