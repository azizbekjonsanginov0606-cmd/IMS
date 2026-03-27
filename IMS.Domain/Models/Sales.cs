using System.ComponentModel.DataAnnotations;

namespace IMS.Domain.Models;

public class Sales
{
    public int Id { get; set; }
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int QuantitySold { get; set; }
    [Required]
    public DateTime SaleDate { get; set; }


    public Products Products { get; set; } = null!;

}
