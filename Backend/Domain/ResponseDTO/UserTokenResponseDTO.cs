namespace Domain.ResponseDTO
{
    public class UserTokenResponseDTO
    {
        public string? RefreshToken { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string? Role { get; set; }
    }
}
