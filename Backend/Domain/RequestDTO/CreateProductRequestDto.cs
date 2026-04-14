using System.ComponentModel.DataAnnotations;

namespace Domain.RequestDTO;

public class CreateProductRequestDto
{
    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
    [MaxLength(255, ErrorMessage = "Tên sản phẩm không được vượt quá 255 ký tự")]
    public string Name { get; set; } = null!;

    [MaxLength(2000, ErrorMessage = "Mô tả không được vượt quá 2000 ký tự")]
    public string? Description { get; set; }

    [MaxLength(500, ErrorMessage = "Mô tả ngắn không được vượt quá 500 ký tự")]
    public string? ShortDescription { get; set; }

    [Required(ErrorMessage = "SKU là bắt buộc")]
    [MaxLength(100, ErrorMessage = "SKU không được vượt quá 100 ký tự")]
    public string Sku { get; set; } = null!;

    [Required(ErrorMessage = "CategoryId là bắt buộc")]
    public Guid CategoryId { get; set; }

    [Required(ErrorMessage = "BrandId là bắt buộc")]
    public Guid BrandId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá tối thiểu phải >= 0")]
    public decimal? MinPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá tối đa phải >= 0")]
    public decimal? MaxPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Trọng lượng phải >= 0")]
    public decimal? Weight { get; set; }

    [MaxLength(1000, ErrorMessage = "Thành phần không được vượt quá 1000 ký tự")]
    public string? Ingredients { get; set; }

    [MaxLength(1000, ErrorMessage = "Hướng dẫn sử dụng không được vượt quá 1000 ký tự")]
    public string? HowToUse { get; set; }

    public bool? IsActive { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public bool IsNewArrival { get; set; } = false;

    public bool IsBestSeller { get; set; } = false;

    [Range(0, int.MaxValue, ErrorMessage = "Tổng kho phải >= 0")]
    public int TotalStock { get; set; } = 0;

    [MaxLength(255, ErrorMessage = "Meta title không được vượt quá 255 ký tự")]
    public string? MetaTitle { get; set; }

    [MaxLength(500, ErrorMessage = "Meta description không được vượt quá 500 ký tự")]
    public string? MetaDescription { get; set; }
}