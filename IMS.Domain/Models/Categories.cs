using System.ComponentModel.DataAnnotations;

namespace IMS.Domain.Models;

public class Categories
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    
    public ICollection<Products> Products { get; set; } = [];
}
