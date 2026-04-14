namespace Domain.RequestDTO
{
    public class RefreshTokenRequestDTO
    {
        public string RefreshToken { get; set; }
        public Guid UserId { get; set; }
    }
}
