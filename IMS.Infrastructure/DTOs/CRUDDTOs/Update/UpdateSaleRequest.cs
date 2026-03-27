using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Update;

public class UpdateSaleRequest
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int QuantitySold { get; set; }

    public DateTime SaleDate { get; set; }
}