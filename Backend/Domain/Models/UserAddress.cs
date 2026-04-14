namespace Domain.Models;

public partial class UserAddress
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string AddressLine { get; set; } = null!;
    public string? ProvinceCode { get; set; }
    public string? WardCode { get; set; }
    public string? RecipientName { get; set; }
    public string? RecipientPhone { get; set; }
    public bool IsDefault { get; set; }
    public bool IsDelete { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public virtual User? User { get; set; }
    public virtual Province? ProvinceCodeNavigation { get; set; }
    public virtual Ward? WardCodeNavigation { get; set; }
}