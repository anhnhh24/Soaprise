using Domain.Models;
using Domain.ResponseDTO;

namespace Domain.Converter;

public class ProductResponseConverter : IConverter<Product, ProductResponseDto>
{
    public ProductResponseDto ToDTO(Product model)
    {
        return new ProductResponseDto
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
            Sku = model.Sku,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            MinPrice = model.MinPrice,
            MaxPrice = model.MaxPrice,
            Weight = model.Weight,
            Ingredients = model.Ingredients,
            HowToUse = model.HowToUse,
            IsActive = model.IsActive,
            IsFeatured = model.IsFeatured,
            IsNewArrival = model.IsNewArrival,
            IsBestSeller = model.IsBestSeller,
            TotalStock = model.TotalStock,
            MetaTitle = model.MetaTitle,
            MetaDescription = model.MetaDescription,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            CreatedBy = model.CreatedBy,
            CategoryName = model.Category?.Name,
            BrandName = model.Brand?.Name
        };
    }

    public Product ToModel(ProductResponseDto dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            ShortDescription = dto.ShortDescription,
            Sku = dto.Sku,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            MinPrice = dto.MinPrice,
            MaxPrice = dto.MaxPrice,
            Weight = dto.Weight,
            Ingredients = dto.Ingredients,
            HowToUse = dto.HowToUse,
            IsActive = dto.IsActive,
            IsFeatured = dto.IsFeatured,
            IsNewArrival = dto.IsNewArrival,
            IsBestSeller = dto.IsBestSeller,
            TotalStock = dto.TotalStock,
            MetaTitle = dto.MetaTitle,
            MetaDescription = dto.MetaDescription,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            CreatedBy = dto.CreatedBy
        };
    }

    public IEnumerable<ProductResponseDto> ToListDTO(IEnumerable<Product> models)
    {
        return models.Select(ToDTO).ToList();
    }

    public IEnumerable<Product> ToListModel(IEnumerable<ProductResponseDto> dtos)
    {
        return dtos.Select(ToModel).ToList();
    }
}