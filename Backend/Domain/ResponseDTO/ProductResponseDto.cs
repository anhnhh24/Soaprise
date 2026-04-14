using Application.Ultilities;

namespace Domain.ResponseDTO;

public class ProductResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? ShortDescription { get; set; }
    public string Sku { get; set; } = null!;
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? Weight { get; set; }
    public string? MinPriceFormatted => MinPrice.HasValue ? Common.FormatPrice(MinPrice.Value) : null;
    public string? MaxPriceFormatted => MaxPrice.HasValue ? Common.FormatPrice(MaxPrice.Value) : null;
    public string? WeightFormatted => Weight.HasValue ? Common.FormatPrice(Weight.Value) : null;
    public string? Ingredients { get; set; }
    public string? HowToUse { get; set; }
    public bool? IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsBestSeller { get; set; }
    public int TotalStock { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public string? CategoryName { get; set; }
    public string? BrandName { get; set; }
    public List<FileDTO> ImageUrl { get; set; }
}
