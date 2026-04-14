namespace Domain.RequestDTO;

public class ProductFilterRequestDto
{
    public string? Name { get; set; } = null;

    public Guid? CategoryId { get; set; } = null;
    
    public Guid? BrandId { get; set; } = null;
    
    public decimal? MinPrice { get; set; } = null;
    
    public decimal? MaxPrice { get; set; } = null;
    
    public bool? IsActive { get; set; } = null;
    
    public bool? IsFeatured { get; set; } = null;
    
    public bool? IsBestSeller { get; set; } = null;
}