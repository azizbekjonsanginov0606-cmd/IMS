using IMS.Common;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;

namespace IMS.Infrastructure.Interfaces;

public interface IStockAdjustmentService
{
    Task<Result<IEnumerable<StockAdjustmentDto>>> GetAllAsync();
    Task<Result<StockAdjustmentDto>> GetByIdAsync(int id);
    Task<Result<StockAdjustmentDto>> CreateAsync(CreateStockAdjustmentRequest request);
    Task<Result<StockAdjustmentDto>> UpdateAsync(int id, UpdateStockAdjustmentRequest request);
    Task<Result<bool>> DeleteAsync(int id);

    // GET /api/stock-adjustments/history?productId=1
    Task<Result<IEnumerable<AdjustmentShortDto>>> GetHistoryAsync(int productId);
}
