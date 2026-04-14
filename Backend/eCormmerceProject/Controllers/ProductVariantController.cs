using Application.IService;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductVariantController : ControllerBase
{
    private readonly IProductVariantService _service;

    public ProductVariantController(IProductVariantService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<BaseResponseDTO<ProductVariantResponseDto>>> CreateProductVariant(
        [FromBody] CreateProductVariantRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponseDTO<ProductVariantResponseDto> { Status = 400, Message = "Invalid model state" });
        }
        
        var response = await _service.CreateProductVariantAsync(request);
        return StatusCode(response.Status, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<ProductVariantResponseDto>>> UpdateProductVariant(Guid id,
        [FromBody] UpdateProductVariantRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponseDTO<ProductVariantResponseDto> { Status = 400, Message = "Invalid model state" });
        }
        
        var response = await _service.UpdateProductVariantAsync(id, request);
        return StatusCode(response.Status, response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<bool>>> DeleteProductVariant(Guid id)
    {
        var response = await _service.DeleteProductVariantAsync(id);
        return StatusCode(response.Status, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<ProductVariantResponseDto>>> GetProductVariantById(Guid id)
    {
        var response = await _service.GetProductVariantByIdAsync(id);
        return StatusCode(response.Status, response);
    }

    [HttpGet("product/{productId:guid}")]
    public async Task<ActionResult<BaseResponseDTO<IEnumerable<ProductVariantResponseDto>>>> GetVariantsForProduct(Guid productId)
    {
        var response = await _service.GetVariantsForProductAsync(productId);
        return StatusCode(response.Status, response);
    }
}