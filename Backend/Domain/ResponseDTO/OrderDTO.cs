using System;

namespace Domain.ResponseDTO
{
    public class OrderDTO
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public Guid UserId { get; set; }

        public string OrderStatus { get; set; } = null!;
        public string PaymentStatus { get; set; } = null!;
        public string PaymentMethod { get; set; } = null!;

        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalAmount { get; set; }

        public string ShippingFullName { get; set; } = null!;
        public string ShippingPhone { get; set; } = null!;
        public string ShippingAddress { get; set; } = null!;
        public string ShippingMethod { get; set; } = null!;
        public string? ShippingCode { get; set; }

        public string? CouponCode { get; set; }
        public string? CustomerNotes { get; set; }
        public string? AdminNotes { get; set; }

        public DateTime OrderDate { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public IReadOnlyList<OrderItemDTO> Items { get; set; } = Array.Empty<OrderItemDTO>();
    }

    public class OrderItemDTO
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid VariantId { get; set; }
        public string? ImageUrl { get; set; }
        public string ProductName { get; set; } = null!;
        public string VariantName { get; set; } = null!;
        public string VariantSku { get; set; } = null!;

        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}