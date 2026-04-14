using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Http;

namespace Application.IService;

public interface IProductService
{
    Task<BaseResponseDTO<ProductResponseDto>> CreateProductAsync(CreateProductRequestDto request);
    Task<BaseResponseDTO<ProductResponseDto>> GetProductByIdAsync(Guid id);
    Task<BaseResponseDTO<ProductResponseDto>> UpdateProductAsync(Guid id, UpdateProductRequestDto request);
    Task<BaseResponseDTO<bool>> DeleteProductAsync(Guid id);
    Task<BaseResponseDTO<ProductListWithTotalDto>> GetAllProductsAsync(PageRequestDto request);
    Task<BaseResponseDTO<IEnumerable<ProductResponseDto>>> GetFilteredProductsAsync(
        ProductFilterRequestDto filterRequest, PageRequestDto pageRequest);
    Task<BaseResponseDTO<string>> UploadProductImageAsync(Guid productId, IFormFile image);
    Task<BaseResponseDTO<ProductListWithTotalDto>> FilterByBrandAndCategoryIdAsync(Guid? brandId, Guid? categoryId);
}