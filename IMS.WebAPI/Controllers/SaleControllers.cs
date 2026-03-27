using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.ProductDto;
using IMS.Infrastructure.DTOs.ModelsDTOs.SaleDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.WebAPI.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _saleService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _saleService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create( CreateSaleRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _saleService.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id,  UpdateSaleRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _saleService.UpdateAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _saleService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate(DateTime fromDate, DateTime toDate)
    {
        if (fromDate > toDate)
            return BadRequest(Result<string>.Fail("fromDate toDate-аз хурд бошад"));

        var result = await _saleService.GetByDateRangeAsync(fromDate, toDate);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts()
    {
        var result = await _saleService.GetTopProductsAsync();
        return StatusCode(result.StatusCode, result);
    }
}
