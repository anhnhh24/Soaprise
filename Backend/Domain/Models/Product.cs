namespace Domain.Models;

public partial class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public string Sku { get; set; } = null!;

    public Guid CategoryId { get; set; }

    public Guid BrandId { get; set; }

    /// <summary>
    /// Lowest variant price
    /// </summary>
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// Highest variant price
    /// </summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// Weight in grams
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// Product ingredients
    /// </summary>
    public string? Ingredients { get; set; }

    /// <summary>
    /// Usage instructions
    /// </summary>
    public string? HowToUse { get; set; }

    public bool? IsActive { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsNewArrival { get; set; }

    public bool IsBestSeller { get; set; }

    /// <summary>
    /// Sum of all variant stocks
    /// </summary>
    public int TotalStock { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
}
