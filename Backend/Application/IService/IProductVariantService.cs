using Domain.RequestDTO;
using Domain.ResponseDTO;

namespace Application.IService;

public interface IProductVariantService
{
    Task<BaseResponseDTO<ProductVariantResponseDto>> CreateProductVariantAsync(CreateProductVariantRequestDto request);
    Task<BaseResponseDTO<ProductVariantResponseDto>> UpdateProductVariantAsync(Guid variantId, UpdateProductVariantRequestDto request);
    Task<BaseResponseDTO<bool>> DeleteProductVariantAsync(Guid variantId);
    Task<BaseResponseDTO<ProductVariantResponseDto>> GetProductVariantByIdAsync(Guid variantId);
    Task<BaseResponseDTO<IEnumerable<ProductVariantResponseDto>>> GetVariantsForProductAsync(Guid productId);
}