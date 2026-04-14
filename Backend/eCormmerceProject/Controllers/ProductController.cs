using Application.IService;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService service) : ControllerBase
{
    private readonly IProductService _service = service;
    
    [HttpPost]
    public async Task<ActionResult<BaseResponseDTO<ProductResponseDto>>> CreateProduct(
        [FromBody] CreateProductRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponseDTO<ProductResponseDto>
            {
                Status = 400,
                Message = "Invalid model state",
                Data = null
            });
        }
        
        var response = await _service.CreateProductAsync(request);
        return StatusCode(response.Status, response);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<ProductResponseDto>>> GetProductById(Guid id)
    {
        var response = await _service.GetProductByIdAsync(id);
        return StatusCode(response.Status, response);
    }
    
    [HttpGet]
    public async Task<ActionResult<BaseResponseDTO<IEnumerable<ProductResponseDto>>>> GetAllProducts(
        [FromQuery] PageRequestDto request)
    {
        var response = await _service.GetAllProductsAsync(request);
        return StatusCode(response.Status, response);
    }
    
    [HttpGet("filter")]
    public async Task<ActionResult<BaseResponseDTO<IEnumerable<ProductResponseDto>>>> GetFilteredProducts(
        [FromQuery] ProductFilterRequestDto filterRequest, [FromQuery] PageRequestDto pageRequest)
    {
        var response = await _service.GetFilteredProductsAsync(filterRequest, pageRequest);
        return StatusCode(response.Status, response);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<ProductResponseDto>>> UpdateProduct(Guid id, 
        [FromBody] UpdateProductRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponseDTO<ProductResponseDto>
            {
                Status = 400,
                Message = "Invalid model state",
                Data = null
            });
        }
        
        var response = await _service.UpdateProductAsync(id, request);
        return StatusCode(response.Status, response);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<BaseResponseDTO<bool>>> DeleteProduct(Guid id)
    {
        var response = await _service.DeleteProductAsync(id);
        return StatusCode(response.Status, response);
    }
    
    [HttpPost("{id:guid}/upload-image")]
    public async Task<ActionResult<BaseResponseDTO<string>>> UploadProductImage(Guid id, IFormFile image)
    {
        var response = await _service.UploadProductImageAsync(id, image);
        return StatusCode(response.Status, response);
    }
    [HttpGet("filter-by-brand-category")]
    public async Task<ActionResult<BaseResponseDTO<ProductListWithTotalDto>>> FilterByBrandAndCategoryId(
    [FromQuery] Guid? brandId, [FromQuery] Guid? categoryId)
    {
        var response = await _service.FilterByBrandAndCategoryIdAsync(brandId, categoryId);
        return StatusCode(response.Status, response);
    }

}