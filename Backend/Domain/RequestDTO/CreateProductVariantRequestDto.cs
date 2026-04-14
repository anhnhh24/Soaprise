using System.ComponentModel.DataAnnotations;

namespace Domain.RequestDTO;

public class CreateProductVariantRequestDto
{
    [Required(ErrorMessage = "ProductId là bắt buộc")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "Tên biến thể là bắt buộc")]
    [MaxLength(255)]
    public string VariantName { get; set; } = null!;

    [Required(ErrorMessage = "SKU biến thể là bắt buộc")]
    [MaxLength(100)]
    public string VariantSku { get; set; } = null!;

    [MaxLength(1000)]
    public string? VariantDescription { get; set; }

    [Required(ErrorMessage = "Giá là bắt buộc")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá phải >= 0")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá so sánh phải >= 0")]
    public decimal? ComparePrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá vốn phải >= 0")]
    public decimal? CostPrice { get; set; }

    [Required(ErrorMessage = "Số lượng kho là bắt buộc")]
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng kho phải >= 0")]
    public int StockQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng đã đặt phải >= 0")]
    public int ReservedQuantity { get; set; } = 0;

    [Range(0, int.MaxValue, ErrorMessage = "Ngưỡng tồn kho thấp phải >= 0")]
    public int LowStockThreshold { get; set; } = 0;

    public bool? IsActive { get; set; } = true;

    public bool IsDefault { get; set; } = false;

    public int SortOrder { get; set; } = 0;
}