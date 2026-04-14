using Domain.Enums;
using Domain.Models;
using Domain.RequestDTO;
using StackExchange.Redis;

namespace Application.OTP
{
    public interface IOtpService
    {
        Task<bool> SendOtpAsync(string Email, string Username, OtpType OtpType);
        Task<OtpVerifyResult> VerifyOtpAsync(string Email, string OtpCode, OtpType OtpType);
    }
}
