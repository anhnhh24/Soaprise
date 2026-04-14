namespace Domain.Models;

public partial class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public Guid VariantId { get; set; }

    /// <summary>
    /// Product name at time of order
    /// </summary>
    public string ProductName { get; set; } = null!;

    /// <summary>
    /// Variant name: Đỏ Ruby - 120ml
    /// </summary>
    public string VariantName { get; set; } = null!;

    /// <summary>
    /// SKU at time of order
    /// </summary>
    public string VariantSku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;
}
