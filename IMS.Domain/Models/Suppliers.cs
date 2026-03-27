using System.ComponentModel.DataAnnotations;

namespace IMS.Domain.Models;

public class Suppliers
{
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Phone { get; set; }= string.Empty;


    public ICollection<Products> Products { get; set; } = [];
}
