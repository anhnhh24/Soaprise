namespace Domain.RequestDTO
{
    public class UserUpdateRequestDTO
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
