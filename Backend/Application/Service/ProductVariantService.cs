using Application.IService;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace Application.Service;

public class ProductVariantService : IProductVariantService
{
    private readonly IRepository<ProductVariant> _variantRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IConverter<ProductVariant, ProductVariantResponseDto> _converter;
    private readonly IConverter<ProductVariant, CreateProductVariantRequestDto> _createConverter;

    public ProductVariantService(
        IRepository<ProductVariant> variantRepository,
        IRepository<Product> productRepository,
        IConverter<ProductVariant, ProductVariantResponseDto> converter,
        IConverter<ProductVariant, CreateProductVariantRequestDto> createConverter)
    {
        _variantRepository = variantRepository;
        _productRepository = productRepository;
        _converter = converter;
        _createConverter = createConverter;
    }
    
    public async Task<BaseResponseDTO<ProductVariantResponseDto>> CreateProductVariantAsync(CreateProductVariantRequestDto request)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
            {
                return new BaseResponseDTO<ProductVariantResponseDto> { Status = 404, Message = "Product not found." };
            }

            var existingSku = await _variantRepository.GetOneAsync(v => v.VariantSku == request.VariantSku);
            if (existingSku != null)
            {
                return new BaseResponseDTO<ProductVariantResponseDto> { Status = 400, Message = "Variant SKU already exists." };
            }

            var newVariant = _createConverter.ToModel(request);
            newVariant.Id = Guid.NewGuid();
            newVariant.CreatedAt = DateTime.UtcNow;
            newVariant.AvailableQuantity = newVariant.StockQuantity - newVariant.ReservedQuantity; 
            
            await _variantRepository.AddAsync(newVariant);

            await UpdateProductAggregatesAsync(request.ProductId);

            var createdVariant = await GetVariantWithProductAsync(newVariant.Id);
            var responseDto = _converter.ToDTO(createdVariant!);
            
            return new BaseResponseDTO<ProductVariantResponseDto>
            {
                Status = 201,
                Message = "Product variant created successfully.",
                Data = responseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductVariantResponseDto> { Status = 500, Message = e.Message };
        }
    }
    
    public async Task<BaseResponseDTO<ProductVariantResponseDto>> UpdateProductVariantAsync(Guid variantId, UpdateProductVariantRequestDto request)
    {
        try
        {
            var existingVariant = await _variantRepository.GetByIdAsync(variantId);
            if (existingVariant == null)
            {
                return new BaseResponseDTO<ProductVariantResponseDto> { Status = 404, Message = "Product variant not found." };
            }
            
            var oldProductId = existingVariant.ProductId;

            var skuExists = await _variantRepository.GetOneAsync(v => v.VariantSku == request.VariantSku && v.Id != variantId);
            if (skuExists != null)
            {
                return new BaseResponseDTO<ProductVariantResponseDto> { Status = 400, Message = "Variant SKU already exists." };
            }

            existingVariant.ProductId = request.ProductId;
            existingVariant.VariantName = request.VariantName;
            existingVariant.VariantSku = request.VariantSku;
            existingVariant.VariantDescription = request.VariantDescription;
            existingVariant.Price = request.Price;
            existingVariant.ComparePrice = request.ComparePrice;
            existingVariant.CostPrice = request.CostPrice;
            existingVariant.StockQuantity = request.StockQuantity;
            existingVariant.ReservedQuantity = request.ReservedQuantity;
            existingVariant.LowStockThreshold = request.LowStockThreshold;
            existingVariant.IsActive = request.IsActive;
            existingVariant.IsDefault = request.IsDefault;
            existingVariant.SortOrder = request.SortOrder;
            existingVariant.UpdatedAt = DateTime.UtcNow;
            existingVariant.AvailableQuantity = existingVariant.StockQuantity - existingVariant.ReservedQuantity;

            await _variantRepository.UpdateAsync(existingVariant);

            await UpdateProductAggregatesAsync(existingVariant.ProductId);
            if (oldProductId != existingVariant.ProductId)
            {
                await UpdateProductAggregatesAsync(oldProductId);
            }

            var updatedVariant = await GetVariantWithProductAsync(variantId);
            var responseDto = _converter.ToDTO(updatedVariant!);
            
            return new BaseResponseDTO<ProductVariantResponseDto>
            {
                Status = 200,
                Message = "Product variant updated successfully.",
                Data = responseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductVariantResponseDto> { Status = 500, Message = e.Message };
        }
    }

    public async Task<BaseResponseDTO<bool>> DeleteProductVariantAsync(Guid variantId)
    {
        try
        {
            var existingVariant = await _variantRepository.GetByIdAsync(variantId);
            if (existingVariant == null)
            {
                return new BaseResponseDTO<bool> { Status = 404, Message = "Product variant not found.", Data = false };
            }

            existingVariant.IsActive = false;
            existingVariant.UpdatedAt = DateTime.UtcNow;
            await _variantRepository.UpdateAsync(existingVariant);

            await UpdateProductAggregatesAsync(existingVariant.ProductId);

            return new BaseResponseDTO<bool> { Status = 200, Message = "Product variant deactivated.", Data = true };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<bool> { Status = 500, Message = e.Message, Data = false };
        }
    }

    public async Task<BaseResponseDTO<ProductVariantResponseDto>> GetProductVariantByIdAsync(Guid variantId)
    {
        try
        {
            var variant = await GetVariantWithProductAsync(variantId);
            if (variant == null)
            {
                return new BaseResponseDTO<ProductVariantResponseDto> { Status = 404, Message = "Product variant not found." };
            }

            var responseDto = _converter.ToDTO(variant);
            return new BaseResponseDTO<ProductVariantResponseDto> { Status = 200, Message = "Success", Data = responseDto };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductVariantResponseDto> { Status = 500, Message = e.Message };
        }
    }

    public async Task<BaseResponseDTO<IEnumerable<ProductVariantResponseDto>>> GetVariantsForProductAsync(Guid productId)
    {
        try
        {
            var variants = await _variantRepository.GetListAsync(
                filter: v => v.ProductId == productId,
                orderBy: q => q.OrderBy(v => v.SortOrder).ThenBy(v => v.VariantName),
                include: q => q.Include(v => v.Product)
            );

            var responseDto = _converter.ToListDTO(variants);
            return new BaseResponseDTO<IEnumerable<ProductVariantResponseDto>> { Status = 200, Message = "Success", Data = responseDto };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<IEnumerable<ProductVariantResponseDto>> { Status = 500, Message = e.Message };
        }
    }

    private async Task<ProductVariant?> GetVariantWithProductAsync(Guid variantId)
    {
        return await _variantRepository.GetOneAsync(
            filter: v => v.Id == variantId,
            include: q => q.Include(v => v.Product)
        );
    }

    private async Task UpdateProductAggregatesAsync(Guid productId)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null) return;

        var activeVariants = await _variantRepository.GetListAsync(
            filter: v => v.ProductId == productId && v.IsActive == true
        );

        if (activeVariants.Any())
        {
            product.MinPrice = activeVariants.Min(v => v.Price);
            product.MaxPrice = activeVariants.Max(v => v.Price);
            product.TotalStock = activeVariants.Sum(v => v.StockQuantity); 
        }
        else
        {
            product.MinPrice = null;
            product.MaxPrice = null;
            product.TotalStock = 0;
            product.IsActive = false; 
        }
        
        product.UpdatedAt = DateTime.UtcNow;
        await _productRepository.UpdateAsync(product);
    }
}