using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.GET;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<ProductDto>>> GetAllAsync(ProductFilterRequest filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;

        var query = _context.Products
            .Include(p => p.Categories)
            .Include(p => p.Suppliers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Name.ToLower().Contains(filter.Search.ToLower()));

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (filter.SupplierId.HasValue)
            query = query.Where(p => p.SupplierId == filter.SupplierId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((filter.Page - 1) * filter.PageSize)  
            .Take(filter.PageSize)                        
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                QuantityInStock = p.QuantityInStock,
                CategoryId = p.CategoryId,
                CategoryName = p.Categories != null ? p.Categories.Name : "Бе категория",
                SupplierId = p.SupplierId,
                SupplierName = p.Suppliers != null ? p.Suppliers.Name : "Бе таъминкунанда"
            })
            .ToListAsync();

        return Result<PagedResult<ProductDto>>.Ok(new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        });
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Categories)
            .Include(p => p.Suppliers)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return Result<ProductDto>.NotFound($"Мол бо Id={id} ёфт нашуд");

        return Result<ProductDto>.Ok(new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            QuantityInStock = product.QuantityInStock,
            CategoryId = product.CategoryId,
            CategoryName = product.Categories?.Name ?? "Бе категория",
            SupplierId = product.SupplierId,
            SupplierName = product.Suppliers?.Name ?? "Бе таъминкунанда"
        });
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);
        if (!categoryExists)
            return Result<ProductDto>.Fail($"Категория бо Id={request.CategoryId} мавҷуд нест");

        var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == request.SupplierId);
        if (!supplierExists)
            return Result<ProductDto>.Fail($"Таъминкунанда бо Id={request.SupplierId} мавҷуд нест");

        var product = new Products
        {
            Name = request.Name,
            Price = request.Price,
            QuantityInStock = request.QuantityInStock,
            CategoryId = request.CategoryId,
            SupplierId = request.SupplierId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Categories).LoadAsync();
        await _context.Entry(product).Reference(p => p.Suppliers).LoadAsync();

        return Result<ProductDto>.Created(new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            QuantityInStock = product.QuantityInStock,
            CategoryId = product.CategoryId,
            CategoryName = product.Categories?.Name ?? "Бе категория",
            SupplierId = product.SupplierId,
            SupplierName = product.Suppliers?.Name ?? "Бе таъминкунанда"
        });
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _context.Products
            .Include(p => p.Categories)
            .Include(p => p.Suppliers)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return Result<ProductDto>.NotFound($"Мол бо Id={id} ёфт нашуд");

        if (!await _context.Categories.AnyAsync(c => c.Id == request.CategoryId))
            return Result<ProductDto>.Fail("Категория ёфт нашуд");

        if (!await _context.Suppliers.AnyAsync(s => s.Id == request.SupplierId))
            return Result<ProductDto>.Fail("Таъминкунанда ёфт нашуд");

        product.Name = request.Name;
        product.Price = request.Price;
        product.QuantityInStock = request.QuantityInStock;
        product.CategoryId = request.CategoryId;
        product.SupplierId = request.SupplierId;

        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Categories).LoadAsync();
        await _context.Entry(product).Reference(p => p.Suppliers).LoadAsync();

        return Result<ProductDto>.Ok(new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            QuantityInStock = product.QuantityInStock,
            CategoryId = product.CategoryId,
            CategoryName = product.Categories?.Name ?? "Бе категория",
            SupplierId = product.SupplierId,
            SupplierName = product.Suppliers?.Name ?? "Бе таъминкунанда"
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            return Result<bool>.NotFound($"Мол бо Id={id} ёфт нашуд");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Мол бомуваффақият нест карда шуд");
    }

    public async Task<Result<ProductDetailDto>> GetDetailsAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Categories)
            .Include(p => p.Suppliers)
            .Include(p => p.Sales)           
            .Include(p => p.StockAdjustments) 
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return Result<ProductDetailDto>.NotFound($"Мол бо Id={id} ёфт нашуд");

        return Result<ProductDetailDto>.Ok(new ProductDetailDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            QuantityInStock = product.QuantityInStock,
            Category = product.Categories?.Name ?? "Бе категория",
            Supplier = product.Suppliers?.Name ?? "Бе таъминкунанда",
            Sales = product.Sales?.Select(s => new SaleShortDto
            {
                Quantity = s.QuantitySold,
                Date = s.SaleDate
            }).ToList() ?? new List<SaleShortDto>(),
            Adjustments = product.StockAdjustments?.Select(a => new AdjustmentShortDto
            {
                AdjustmentDate = a.AdjustmentDate,
                Amount = a.AdjustmentAmount,
                Reason = a.Reason
            }).ToList() ?? new List<AdjustmentShortDto>()
        });
    }

    public async Task<Result<IEnumerable<LowStockProductDto>>> GetLowStockAsync()
    {
        var products = await _context.Products
            .Where(p => p.QuantityInStock < 5)
            .Select(p => new LowStockProductDto
            {
                Id = p.Id,
                Name = p.Name,
                QuantityInStock = p.QuantityInStock
            })
            .OrderBy(p => p.QuantityInStock)
            .ToListAsync();

        return Result<IEnumerable<LowStockProductDto>>.Ok(products);
    }

    public async Task<Result<ProductStatisticsDto>> GetStatisticsAsync()
    {
        var totalProducts = await _context.Products.CountAsync();

        var averagePrice = totalProducts > 0
            ? await _context.Products.AverageAsync(p => (decimal?)p.Price) ?? 0
            : 0;

        var totalSold = await _context.Sales.SumAsync(s => (int?)s.QuantitySold) ?? 0;

        return Result<ProductStatisticsDto>.Ok(new ProductStatisticsDto
        {
            TotalProducts = totalProducts,
            AveragePrice = Math.Round(averagePrice, 2),
            TotalSold = totalSold
        });
    }
}
