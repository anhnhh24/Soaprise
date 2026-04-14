using Domain.RequestDTO;

namespace Domain.ResponseDTO
{
    public class UsersWithTotalCountDTO
    {
        public IEnumerable<UserResponseDTO> Users { get; set; } = [];
        public int TotalCounts { get; set; }
    }
}
