using IMS.Common;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.Interfaces;
using IMS.Infrastructure.DTOs.ModelsDTOs.SupplierDto;
using Microsoft.EntityFrameworkCore;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Domain.Models;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;

namespace IMS.Infrastructure.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _context;

    public SupplierService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IEnumerable<SupplierDto>>> GetAllAsync()
    {
        var suppliers = await _context.Suppliers
            .Select(s => new SupplierDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                ProductCount = s.Products.Count
            })
            .ToListAsync();

        return Result<IEnumerable<SupplierDto>>.Ok(suppliers);
    }

    public async Task<Result<SupplierDto>> GetByIdAsync(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier is null)
            return Result<SupplierDto>.NotFound($"Таъминкунанда бо Id={id} ёфт нашуд");

        return Result<SupplierDto>.Ok(new SupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            ProductCount = supplier.Products.Count
        });
    }

    public async Task<Result<SupplierDto>> CreateAsync(CreateSupplierRequest request)
    {
        var supplier = new Suppliers
        {
            Name = request.Name,
            Phone = request.Phone
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return Result<SupplierDto>.Created(new SupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            ProductCount = 0
        });
    }

    public async Task<Result<SupplierDto>> UpdateAsync(int id, UpdateSupplierRequest request)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
            return Result<SupplierDto>.NotFound($"Таъминкунанда бо Id={id} ёфт нашуд");

        supplier.Name = request.Name;
        supplier.Phone = request.Phone;
        await _context.SaveChangesAsync();

        return Result<SupplierDto>.Ok(new SupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier is null)
            return Result<bool>.NotFound($"Таъминкунанда бо Id={id} ёфт нашуд");

        if (supplier.Products.Any())
            return Result<bool>.Fail("Таъминкунандаро нест карда намешавад — молҳои он мавҷуданд");

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Таъминкунанда нест карда шуд");
    }

    public async Task<Result<IEnumerable<SupplierWithProductsDto>>> GetWithProductsAsync()
    {
        var suppliers = await _context.Suppliers
            .Include(s => s.Products)
            .Select(s => new SupplierWithProductsDto
            {
                SupplierId = s.Id,
                SupplierName = s.Name,
                Products = s.Products.Select(p => p.Name).ToList()
            })
            .ToListAsync();

        return Result<IEnumerable<SupplierWithProductsDto>>.Ok(suppliers);
    }
}

