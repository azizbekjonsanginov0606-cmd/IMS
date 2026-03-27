using IMS.Common;
using IMS.Infrastructure.DTOs.ModelsDTOs;

namespace IMS.Infrastructure.Interfaces;

public interface IDashboardService
{
    Task<Result<DashboardStatisticsDto>> GetStatisticsAsync();
    Task<Result<IEnumerable<DailyRevenueDto>>> GetDailyRevenueAsync();
}
