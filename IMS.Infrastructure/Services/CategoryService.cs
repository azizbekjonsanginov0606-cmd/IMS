using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.CategoryDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _context.Categories
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count 
            })
            .ToListAsync();

        return Result<IEnumerable<CategoryDto>>.Ok(categories);
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return Result<CategoryDto>.NotFound($"Категория бо Id={id} ёфт нашуд");

        return Result<CategoryDto>.Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = category.Products.Count
        });
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryRequest request)
    {
        var exists = await _context.Categories.AnyAsync(c => c.Name == request.Name);
        if (exists)
            return Result<CategoryDto>.Fail($"Категория '{request.Name}' аллакай мавҷуд аст");

        var category = new Categories { Name = request.Name };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Result<CategoryDto>.Created(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = 0
        });
    }

    public async Task<Result<CategoryDto>> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
            return Result<CategoryDto>.NotFound($"Категория бо Id={id} ёфт нашуд");

        var duplicate = await _context.Categories
            .AnyAsync(c => c.Name == request.Name && c.Id != id);
        if (duplicate)
            return Result<CategoryDto>.Fail($"Категория '{request.Name}' аллакай мавҷуд аст");

        category.Name = request.Name;
        await _context.SaveChangesAsync();

        return Result<CategoryDto>.Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return Result<bool>.NotFound($"Категория бо Id={id} ёфт нашуд");

        if (category.Products.Any())
            return Result<bool>.Fail("Категорияро нест карда намешавад — дар он молҳо мавҷуданд");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Категория нест карда шуд");
    }

    
    public async Task<Result<IEnumerable<CategoryWithProductsDto>>> GetWithProductsAsync()
    {
        var categories = await _context.Categories
            .Include(c => c.Products)
            .Select(c => new CategoryWithProductsDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                Products = c.Products.Select(p => new ProductShortDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                }).ToList()
            })
            .ToListAsync();

        return Result<IEnumerable<CategoryWithProductsDto>>.Ok(categories);
    }
}

