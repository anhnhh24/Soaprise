using Domain.Models;
using Domain.ResponseDTO;

namespace Domain.Converter;

public class ProductVariantResponseConverter : IConverter<ProductVariant, ProductVariantResponseDto>
{
    public ProductVariantResponseDto ToDTO(ProductVariant model)
    {
        return new ProductVariantResponseDto
        {
            Id = model.Id,
            ProductId = model.ProductId,
            VariantName = model.VariantName,
            VariantSku = model.VariantSku,
            VariantDescription = model.VariantDescription,
            Price = model.Price,
            ComparePrice = model.ComparePrice,
            CostPrice = model.CostPrice,
            StockQuantity = model.StockQuantity,
            ReservedQuantity = model.ReservedQuantity,
            AvailableQuantity = model.AvailableQuantity,
            LowStockThreshold = model.LowStockThreshold,
            IsActive = model.IsActive,
            IsDefault = model.IsDefault,
            SortOrder = model.SortOrder,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ProductName = model.Product?.Name 
        };
    }

    public ProductVariant ToModel(ProductVariantResponseDto dto)
    {
        return new ProductVariant
        {
            Id = dto.Id,
            ProductId = dto.ProductId,
            VariantName = dto.VariantName,
            VariantSku = dto.VariantSku,
            VariantDescription = dto.VariantDescription,
            Price = dto.Price,
            ComparePrice = dto.ComparePrice,
            CostPrice = dto.CostPrice,
            StockQuantity = dto.StockQuantity,
            ReservedQuantity = dto.ReservedQuantity,
            AvailableQuantity = dto.AvailableQuantity,
            LowStockThreshold = dto.LowStockThreshold,
            IsActive = dto.IsActive,
            IsDefault = dto.IsDefault,
            SortOrder = dto.SortOrder,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }

    public IEnumerable<ProductVariantResponseDto> ToListDTO(IEnumerable<ProductVariant> models)
    {
        return models.Select(ToDTO).ToList();
    }

    public IEnumerable<ProductVariant> ToListModel(IEnumerable<ProductVariantResponseDto> dtos)
    {
        return dtos.Select(ToModel).ToList();
    }
}