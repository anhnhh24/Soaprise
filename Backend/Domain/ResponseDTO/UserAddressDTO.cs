
namespace Domain.ResponseDTO
{
    public class UserAddressDTO
    {
        public Guid Id { get; set; }
        public string AddressLine { get; set; } = null!;
        public WardDTO Ward { get; set; }
        public ProvinceDTO Province { get; set; }
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}