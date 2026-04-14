using Application.Ultilities;

namespace Domain.ResponseDTO;

public class ProductVariantResponseDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string VariantName { get; set; } = null!;
    public string VariantSku { get; set; } = null!;
    public string? VariantDescription { get; set; }
    public decimal Price { get; set; }
    public decimal? ComparePrice { get; set; }
    public decimal? CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int? AvailableQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public bool? IsActive { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public string PriceFormatted => Common.FormatPrice(Price);
    public string? ComparePriceFormatted => ComparePrice.HasValue ? Common.FormatPrice(ComparePrice.Value) : null;
    public string? CostPriceFormatted => CostPrice.HasValue ? Common.FormatPrice(CostPrice.Value) : null;
    
    public string? ProductName { get; set; }
}