namespace Domain.Models;

public partial class ProductReview
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid UserId { get; set; }

    /// <summary>
    /// Review for specific variant
    /// </summary>
    public Guid? VariantId { get; set; }

    /// <summary>
    /// Link to purchase for verification
    /// </summary>
    public Guid? OrderId { get; set; }

    /// <summary>
    /// 1-5 stars
    /// </summary>
    public sbyte Rating { get; set; }

    public string? ReviewTitle { get; set; }

    public string ReviewContent { get; set; } = null!;

    /// <summary>
    /// JSON array of image URLs
    /// </summary>
    public string? ReviewImages { get; set; }

    public bool IsApproved { get; set; }

    /// <summary>
    /// Bought this product
    /// </summary>
    public bool IsVerifiedPurchase { get; set; }

    /// <summary>
    /// Number of helpful votes
    /// </summary>
    public int HelpfulCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public Guid? ApprovedBy { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ProductVariant? Variant { get; set; }
}
