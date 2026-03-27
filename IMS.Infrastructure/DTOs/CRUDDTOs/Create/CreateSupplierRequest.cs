using System.ComponentModel.DataAnnotations;

namespace IMS.Infrastructure.DTOs.CRUDDTOs.Create;

public class CreateSupplierRequest
{
    [Required(ErrorMessage = "Ном ҳатмӣ аст")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон ҳатмӣ аст")]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; } = string.Empty;
}
