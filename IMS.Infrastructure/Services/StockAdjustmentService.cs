using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Services;

public class StockAdjustmentService : IStockAdjustmentService
{
    private readonly AppDbContext _context;

    public StockAdjustmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IEnumerable<StockAdjustmentDto>>> GetAllAsync()
    {
        var adjustments = await _context.StockAdjustments
            .Include(a => a.Products)
            .Select(a => new StockAdjustmentDto
            {
                Id = a.Id,
                ProductId = a.ProductId,
                ProductName = a.Products.Name,
                AdjustmentAmount = a.AdjustmentAmount,
                Reason = a.Reason,
                AdjustmentDate = a.AdjustmentDate
            })
            .OrderByDescending(a => a.AdjustmentDate)
            .ToListAsync();

        return Result<IEnumerable<StockAdjustmentDto>>.Ok(adjustments);
    }

    public async Task<Result<StockAdjustmentDto>> GetByIdAsync(int id)
    {
        var adj = await _context.StockAdjustments
            .Include(a => a.Products)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (adj is null)
            return Result<StockAdjustmentDto>.NotFound($"Тағйирот бо Id={id} ёфт нашуд");

        return Result<StockAdjustmentDto>.Ok(new StockAdjustmentDto
        {
            Id = adj.Id,
            ProductId = adj.ProductId,
            ProductName = adj.Products.Name,
            AdjustmentAmount = adj.AdjustmentAmount,
            Reason = adj.Reason,
            AdjustmentDate = adj.AdjustmentDate
        });
    }

    public async Task<Result<StockAdjustmentDto>> CreateAsync(CreateStockAdjustmentRequest request)
    {
        var product = await _context.Products.FindAsync(request.ProductId);
        if (product is null)
            return Result<StockAdjustmentDto>.NotFound($"Мол бо Id={request.ProductId} ёфт нашуд");

        
        var newQty = product.QuantityInStock + request.AdjustmentAmount;
        if (newQty < 0)
            return Result<StockAdjustmentDto>.Fail(
                $"Тағйирот имконпазир нест. Анбор: {product.QuantityInStock}, " +
                $"Тағйирот: {request.AdjustmentAmount}. Натиҷа манфӣ мешуд.");

        var adj = new StockAdjustments
        {
            ProductId = request.ProductId,
            AdjustmentAmount = request.AdjustmentAmount,
            Reason = request.Reason,
            AdjustmentDate = request.AdjustmentDate ?? DateTime.UtcNow
        };

        product.QuantityInStock = newQty;

        _context.StockAdjustments.Add(adj);
        await _context.SaveChangesAsync();

        return Result<StockAdjustmentDto>.Created(new StockAdjustmentDto
        {
            Id = adj.Id,
            ProductId = adj.ProductId,
            ProductName = product.Name,
            AdjustmentAmount = adj.AdjustmentAmount,
            Reason = adj.Reason,
            AdjustmentDate = adj.AdjustmentDate
        });
    }

    public async Task<Result<StockAdjustmentDto>> UpdateAsync(int id, UpdateStockAdjustmentRequest request)
    {
        var adj = await _context.StockAdjustments
            .Include(a => a.Products)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (adj is null)
            return Result<StockAdjustmentDto>.NotFound($"Тағйирот бо Id={id} ёфт нашуд");

        adj.ProductId = request.ProductId;
        adj.AdjustmentAmount = request.AdjustmentAmount;
        adj.Reason = request.Reason;
        adj.AdjustmentDate = request.AdjustmentDate;

        await _context.SaveChangesAsync();

        return Result<StockAdjustmentDto>.Ok(new StockAdjustmentDto
        {
            Id = adj.Id,
            ProductId = adj.ProductId,
            ProductName = adj.Products.Name,
            AdjustmentAmount = adj.AdjustmentAmount,
            Reason = adj.Reason,
            AdjustmentDate = adj.AdjustmentDate
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var adj = await _context.StockAdjustments.FindAsync(id);
        if (adj is null)
            return Result<bool>.NotFound($"Тағйирот бо Id={id} ёфт нашуд");

        _context.StockAdjustments.Remove(adj);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Тағйирот нест карда шуд");
    }

    public async Task<Result<IEnumerable<AdjustmentShortDto>>> GetHistoryAsync(int productId)
    {
        var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
            return Result<IEnumerable<AdjustmentShortDto>>.NotFound($"Мол бо Id={productId} ёфт нашуд");

        var history = await _context.StockAdjustments
            .Where(a => a.ProductId == productId)
            .Select(a => new AdjustmentShortDto
            {
                AdjustmentDate = a.AdjustmentDate,
                Amount = a.AdjustmentAmount,
                Reason = a.Reason
            })
            .OrderByDescending(a => a.AdjustmentDate)
            .ToListAsync();

        return Result<IEnumerable<AdjustmentShortDto>>.Ok(history);
    }
}
