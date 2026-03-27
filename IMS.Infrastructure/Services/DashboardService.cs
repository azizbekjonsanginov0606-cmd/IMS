using IMS.Common;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.ModelsDTOs;
using IMS.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<Result<DashboardStatisticsDto>> GetStatisticsAsync()
    {
        var totalProducts = await _context.Products.CountAsync();

        var totalRevenue = await _context.Sales
            .Select(s => s.QuantitySold * s.Products.Price)
            .DefaultIfEmpty(0)
            .SumAsync();

        var totalSales = await _context.Sales.CountAsync();

        return Result<DashboardStatisticsDto>.Ok(new DashboardStatisticsDto
        {
            TotalProducts = totalProducts,
            TotalRevenue = Math.Round(totalRevenue, 2),
            TotalSales = totalSales
        });
    }

    public async Task<Result<IEnumerable<DailyRevenueDto>>> GetDailyRevenueAsync()
    {
        var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-6); 

        var revenue = await _context.Sales
            .Where(s => s.SaleDate.Date >= sevenDaysAgo)
            .GroupBy(s => s.SaleDate.Date)  
            .Select(g => new DailyRevenueDto
            {
                Date = DateOnly.FromDateTime(g.Key),
                Revenue = Math.Round(g.Sum(s => (decimal?)s.QuantitySold * s.Products.Price) ?? 0, 2)
            })
            .OrderBy(r => r.Date)
            .ToListAsync();

        return Result<IEnumerable<DailyRevenueDto>>.Ok(revenue);
    }
}
