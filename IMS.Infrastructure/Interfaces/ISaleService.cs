using IMS.Common;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;

namespace IMS.Infrastructure.Interfaces;

public interface ISaleService
{
    Task<Result<IEnumerable<SaleDto>>> GetAllAsync();
    Task<Result<SaleDto>> GetByIdAsync(int id);
    Task<Result<SaleDto>> CreateAsync(CreateSaleRequest request);
    Task<Result<SaleDto>> UpdateAsync(int id, UpdateSaleRequest request);
    Task<Result<bool>> DeleteAsync(int id);

    Task<Result<IEnumerable<SaleByDateDto>>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);

    Task<Result<IEnumerable<TopProductDto>>> GetTopProductsAsync();
}
