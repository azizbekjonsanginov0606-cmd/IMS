using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Update;

public class UpdateCategoryRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}