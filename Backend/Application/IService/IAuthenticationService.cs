using Domain.RequestDTO;
using Domain.ResponseDTO;

namespace Application.IService
{
    public interface IAuthenticationService
    {
        Task<BaseResponseDTO<LoginResponseDTO>> Login(LoginRequestDTO request);
        Task<BaseResponseDTO<LoginResponseDTO>> RefreshToken(RefreshTokenRequestDTO request);
        Task<BaseResponseDTO<bool>> Register(RegisterRequestDTO request);
        Task<BaseResponseDTO<bool>> ConfirmAccount(ConfirmAccountRequestDTO request);
        Task<BaseResponseDTO<bool>> ForgotPassword(string Email);
        Task<BaseResponseDTO<bool>> ResendOtp(string email);
        Task<BaseResponseDTO<bool>> ChangePasswordAsync(string newPassword, Guid Id);
    }
}
