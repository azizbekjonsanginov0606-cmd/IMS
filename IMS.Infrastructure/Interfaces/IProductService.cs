using IMS.Common;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.GET;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;

namespace IMS.Infrastructure.Interfaces;

public interface IProductService
{
    Task<Result<PagedResult<ProductDto>>> GetAllAsync(ProductFilterRequest filter);
    Task<Result<ProductDto>> GetByIdAsync(int id);
    Task<Result<ProductDto>> CreateAsync(CreateProductRequest request);
    Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductRequest request);
    Task<Result<bool>> DeleteAsync(int id);


    Task<Result<ProductDetailDto>> GetDetailsAsync(int id);
    Task<Result<IEnumerable<LowStockProductDto>>> GetLowStockAsync();
    Task<Result<ProductStatisticsDto>> GetStatisticsAsync();
}
