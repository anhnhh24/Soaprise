namespace Domain.ResponseDTO
{
    public class UserResponseDTO
    {
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? AvartarUrl { get; set; }
        public IEnumerable<UserAddressDTO> UserAddresses { get; set; } = new List<UserAddressDTO>();
    }
}