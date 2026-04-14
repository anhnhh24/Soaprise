namespace Domain.Models;

public partial class ProductVariant
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    /// <summary>
    /// Complete: Đỏ Ruby - 120ml
    /// </summary>
    public string VariantName { get; set; } = null!;

    public string VariantSku { get; set; } = null!;

    public string? VariantDescription { get; set; }

    public decimal Price { get; set; }

    /// <summary>
    /// Strikethrough price
    /// </summary>
    public decimal? ComparePrice { get; set; }

    /// <summary>
    /// Cost price for admin
    /// </summary>
    public decimal? CostPrice { get; set; }

    public int StockQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    /// <summary>
    /// Computed field
    /// </summary>
    public int? AvailableQuantity { get; set; }

    public int LowStockThreshold { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>
    /// Default variant to show
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
}
