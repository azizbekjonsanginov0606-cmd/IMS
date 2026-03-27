using IMS.Common;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.Interfaces;
using IMS.Infrastructure.DTOs.ModelsDTOs.SupplierDto;
using Microsoft.EntityFrameworkCore;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Domain.Models;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using Microsoft.AspNetCore.Mvc;

namespace IMS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _supplierService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

  
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _supplierService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _supplierService.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _supplierService.UpdateAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _supplierService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("with-products")]
    public async Task<IActionResult> GetWithProducts()
    {
        var result = await _supplierService.GetWithProductsAsync();
        return StatusCode(result.StatusCode, result);
    }
}
