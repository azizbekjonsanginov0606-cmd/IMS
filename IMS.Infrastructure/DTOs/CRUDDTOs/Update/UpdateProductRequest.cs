using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Update;

public class UpdateProductRequest
{
    [Required(ErrorMessage = "Ном ҳатмӣ аст")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    public int CategoryId { get; set; }
    public int SupplierId { get; set; }
}
