using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RequestDTO
{
    public class CreateCouponRequestDTO
    {
        [Required]
        public string CouponCode { get; set; } = null!;

        [Required]
        public string CouponName { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public string CouponType { get; set; } = null!; // Ví dụ: "Percentage", "FixedAmount"

        [Range(0, double.MaxValue)]
        public decimal DiscountValue { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MinOrderAmount { get; set; }

        public decimal? MaxDiscountAmount { get; set; }

        public int? UsageLimit { get; set; }

        [Range(1, int.MaxValue)]
        public int UsageLimitPerUser { get; set; } = 1;

        [Required]
        public DateTime ValidFrom { get; set; }

        [Required]
        public DateTime ValidTo { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}
