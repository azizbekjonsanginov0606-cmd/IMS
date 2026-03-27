using IMS.Common;
using IMS.Domain.Models;
using IMS.Infrastructure.Data;
using IMS.Infrastructure.DTOs.CRUDDTOs.Create;
using IMS.Infrastructure.DTOs.CRUDDTOs.Update;
using IMS.Infrastructure.DTOs.ModelsDTOs.StockAdjustmentDto;
using IMS.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.WebAPI.Controllers;

[ApiController]
[Route("api/stock-adjustments")]
public class StockAdjustmentsController : ControllerBase
{
    private readonly IStockAdjustmentService _stockService;

    public StockAdjustmentsController(IStockAdjustmentService stockService)
    {
        _stockService = stockService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _stockService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _stockService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create( CreateStockAdjustmentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _stockService.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id,  UpdateStockAdjustmentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(Result<string>.Fail("Маълумот нодуруст аст"));

        var result = await _stockService.UpdateAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _stockService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory( int productId)
    {
        var result = await _stockService.GetHistoryAsync(productId);
        return StatusCode(result.StatusCode, result);
    }
}
