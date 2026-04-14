namespace Domain.Models;

public partial class Coupon
{
    public Guid Id { get; set; }

    public string CouponCode { get; set; } = null!;

    public string CouponName { get; set; } = null!;

    public string? Description { get; set; }

    public string CouponType { get; set; } = null!;

    /// <summary>
    /// Percentage or fixed amount
    /// </summary>
    public decimal DiscountValue { get; set; }

    public decimal MinOrderAmount { get; set; }

    /// <summary>
    /// Max discount for percentage coupons
    /// </summary>
    public decimal? MaxDiscountAmount { get; set; }

    /// <summary>
    /// Total usage limit, null = unlimited
    /// </summary>
    public int? UsageLimit { get; set; }

    public int UsageLimitPerUser { get; set; }

    public int UsageCount { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();

    public virtual User? CreatedByNavigation { get; set; }
}
