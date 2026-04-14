using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RequestDTO
{
    public class UserAddressCreateDTO
    {
        public Guid UserId { get; set; }
        public string AddressLine { get; set; } = null!;
        public string? ProvinceCode { get; set; }
        public string? WardCode { get; set; }
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
    }
}
