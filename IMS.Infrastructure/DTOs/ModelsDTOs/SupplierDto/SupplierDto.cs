namespace IMS.Infrastructure.DTOs.ModelsDTOs.SupplierDto;

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}
