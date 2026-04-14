namespace Domain.Models;

public partial class Payment
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public string PaymentMethod { get; set; } = null!;

    /// <summary>
    /// External transaction ID
    /// </summary>
    public string? TransactionId { get; set; }

    /// <summary>
    /// Internal reference
    /// </summary>
    public string? ReferenceNumber { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string PaymentStatus { get; set; } = null!;

    public DateTime? ProcessedAt { get; set; }

    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}