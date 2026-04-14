using System.ComponentModel.DataAnnotations;

namespace Domain.RequestDTO
{
    public class OrderCreateDTO
    {
        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(255)]
        public string ShippingFullName { get; set; } = null!;

        [Required, MaxLength(20)]
        public string ShippingPhone { get; set; } = null!;

        [Required]
        public string ShippingAddress { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ShippingMethod { get; set; } = null!; 

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; } = null!;

        [MaxLength(50)]
        public string? CouponCode { get; set; }

        [MaxLength(2000)]
        public string? CustomerNotes { get; set; }

        public Guid? UserAddressId { get; set; }

        [MinLength(1, ErrorMessage = "At least one item is required.")]
        [Required]
        public List<OrderCreateItemDTO> Items { get; set; } = new();
    }

    public class OrderCreateItemDTO
    {
        [Required]
        public Guid ProductId { get; set; }

        [Required]
        public Guid VariantId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}