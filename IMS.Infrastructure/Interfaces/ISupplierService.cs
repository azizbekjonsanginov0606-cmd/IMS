using IMS.Common;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.SupplierDto;

namespace IMS.Infrastructure.Interfaces;

public interface ISupplierService
{
    Task<Result<IEnumerable<SupplierDto>>> GetAllAsync();
    Task<Result<SupplierDto>> GetByIdAsync(int id);
    Task<Result<SupplierDto>> CreateAsync(CreateSupplierRequest request);
    Task<Result<SupplierDto>> UpdateAsync(int id, UpdateSupplierRequest request);
    Task<Result<bool>> DeleteAsync(int id);

    Task<Result<IEnumerable<SupplierWithProductsDto>>> GetWithProductsAsync();
}
