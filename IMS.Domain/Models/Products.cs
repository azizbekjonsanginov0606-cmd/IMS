using System.ComponentModel.DataAnnotations;

namespace IMS.Domain.Models;

public class Products
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MinLength(0)]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }
    public int CategoryId { get; set; }
    public int SupplierId { get; set; }

    public Categories Categories { get; set; } =null!;
    public Suppliers Suppliers { get; set; } = null!;
    public ICollection<Sales> Sales { get; set; } = [];
    public ICollection<StockAdjustments> StockAdjustments { get; set; } = [];

}
