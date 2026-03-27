using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Services;

public class SaleService : ISaleService
{
    private readonly AppDbContext _context;

    public SaleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IEnumerable<SaleDto>>> GetAllAsync()
    {
        var sales = await _context.Sales
            .Include(s => s.Products)
            .Select(s => new SaleDto
            {
                Id = s.Id,
                ProductId = s.ProductId,
                ProductName = s.Products.Name,
                QuantitySold = s.QuantitySold,
                SaleDate = s.SaleDate
            })
            .OrderByDescending(s => s.SaleDate) 
            .ToListAsync();

        return Result<IEnumerable<SaleDto>>.Ok(sales);
    }

    public async Task<Result<SaleDto>> GetByIdAsync(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale is null)
            return Result<SaleDto>.NotFound($"Фурӯш бо Id={id} ёфт нашуд");

        return Result<SaleDto>.Ok(new SaleDto
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            ProductName = sale.Products.Name,
            QuantitySold = sale.QuantitySold,
            SaleDate = sale.SaleDate
        });
    }

    public async Task<Result<SaleDto>> CreateAsync(CreateSaleRequest request)
    {
        var product = await _context.Products.FindAsync(request.ProductId);
        if (product is null)
            return Result<SaleDto>.NotFound($"Мол бо Id={request.ProductId} ёфт нашуд");

        if (product.QuantityInStock < request.QuantitySold)
            return Result<SaleDto>.Fail(
                $"Дар анбор танҳо {product.QuantityInStock} адад мавҷуд аст, " +
                $"аммо {request.QuantitySold} адад дархост шуд");

        var sale = new Sales
        {
            ProductId = request.ProductId,
            QuantitySold = request.QuantitySold,
            SaleDate = request.SaleDate ?? DateTime.UtcNow
        };

        product.QuantityInStock -= request.QuantitySold;

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        return Result<SaleDto>.Created(new SaleDto
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            ProductName = product.Name,
            QuantitySold = sale.QuantitySold,
            SaleDate = sale.SaleDate
        });
    }

    public async Task<Result<SaleDto>> UpdateAsync(int id, UpdateSaleRequest request)
    {
        var sale = await _context.Sales
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale is null)
            return Result<SaleDto>.NotFound($"Фурӯш бо Id={id} ёфт нашуд");

        sale.ProductId = request.ProductId;
        sale.QuantitySold = request.QuantitySold;
        sale.SaleDate = request.SaleDate;

        await _context.SaveChangesAsync();

        return Result<SaleDto>.Ok(new SaleDto
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            ProductName = sale.Products.Name,
            QuantitySold = sale.QuantitySold,
            SaleDate = sale.SaleDate
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var sale = await _context.Sales.FindAsync(id);
        if (sale is null)
            return Result<bool>.NotFound($"Фурӯш бо Id={id} ёфт нашуд");

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Фурӯш нест карда шуд");
    }

    public async Task<Result<IEnumerable<SaleByDateDto>>> GetByDateRangeAsync(
        DateTime fromDate, DateTime toDate)
    {
        var toDateEnd = toDate.Date.AddDays(1).AddSeconds(-1);

        var sales = await _context.Sales
            .Include(s => s.Products)
            .Where(s => s.SaleDate >= fromDate && s.SaleDate <= toDateEnd)
            .Select(s => new SaleByDateDto
            {
                SaleId = s.Id,
                ProductName = s.Products.Name,
                QuantitySold = s.QuantitySold,
                SaleDate = s.SaleDate
            })
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();

        return Result<IEnumerable<SaleByDateDto>>.Ok(sales);
    }

    public async Task<Result<IEnumerable<TopProductDto>>> GetTopProductsAsync()
    {
        var topProducts = await _context.Sales
            .GroupBy(s => s.Products.Name)  
            .Select(g => new TopProductDto
            {
                ProductName = g.Key,
                TotalSold = g.Sum(s => s.QuantitySold) 
            })
            .OrderByDescending(x => x.TotalSold) 
            .Take(5)                               
            .ToListAsync();

        return Result<IEnumerable<TopProductDto>>.Ok(topProducts);
    }
}
