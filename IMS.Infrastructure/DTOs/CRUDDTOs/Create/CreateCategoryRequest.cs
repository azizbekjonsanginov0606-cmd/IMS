using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Create;

public class CreateCategoryRequest
{
    [Required(ErrorMessage = "Номи категория ҳатмӣ аст")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

