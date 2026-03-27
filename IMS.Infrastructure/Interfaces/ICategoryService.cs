using IMS.Common;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.CategoryDto;

namespace IMS.Infrastructure.Interfaces;

public interface ICategoryService
{
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<Result<CategoryDto>> GetByIdAsync(int id);
    Task<Result<CategoryDto>> CreateAsync(CreateCategoryRequest request);
    Task<Result<CategoryDto>> UpdateAsync(int id, UpdateCategoryRequest request);
    Task<Result<bool>> DeleteAsync(int id);


    Task<Result<IEnumerable<CategoryWithProductsDto>>> GetWithProductsAsync();
}
