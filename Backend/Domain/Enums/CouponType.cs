using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum CouponType
    {
        percentage,    // Sẽ được map tới 'percentage'
        fixed_amount,   // Sẽ được map tới 'fixed_amount'
        free_shipping   // Sẽ được map tới 'free_shipping'
    }
}
