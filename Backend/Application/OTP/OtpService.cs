using Application.Email;
using Domain.Enums;
using Domain.Models;
using Domain.RequestDTO;
using Infrastructure.Repository;

namespace Application.OTP
{
    public class OtpService : IOtpService
    {
        private readonly IRepository<Userotp> _otpRepository;
        private readonly IEmailService _emailService;
        public OtpService(IRepository<Userotp> otpRepository, IEmailService emailService)
        {
            _otpRepository = otpRepository;
            _emailService = emailService;
        }

        public string GenerateRandomOtp()
        {
            Random random = new Random();
            string otp = string.Concat(Enumerable.Range(0, 6).Select(_ => random.Next(0, 10).ToString()));
            return otp;
        }

        public async Task<bool> SendOtpAsync(string Email, string Username, OtpType OtpType)
        {
            try
            {
                Userotp Otp = new Userotp
                {
                    Id = Guid.NewGuid(),
                    Email = Email,
                    OtpCode = GenerateRandomOtp(),
                    ExpiredDate = DateTime.Now.AddMinutes(1),
                    CreateAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsDelete = 0,
                    OtpType = (int)(object)OtpType
                };
                await _otpRepository.AddAsync(Otp);

                string subject = OtpType.ToString();
                string body = $"Chào {Username},\n\nMã OTP của bạn là: <strong>{Otp.OtpCode}</strong>. Mã này sẽ có hiệu lực trong 1 phút.\n\nTrân trọng,";

                _emailService.SendConfirmationEmailAsync(Email, subject, body);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<OtpVerifyResult> VerifyOtpAsync(string Email, string OtpCode, OtpType OtpType)
        {
            try
            {
                var otpRecord = await _otpRepository.GetOneAsyncUntracked<Userotp>(filter: f => f.Email == Email && f.OtpType == (int)(object)OtpType && f.IsDelete == 0 && f.OtpCode == OtpCode);
                var lastestOtp = await _otpRepository.GetOneAsyncUntracked<Userotp>(filter: f => f.Email == Email && f.OtpType == (int)(object)OtpType && f.IsDelete == 0, orderBy: o => o.OrderByDescending(x => x.CreateAt));
                if (otpRecord == null)
                {
                    return new OtpVerifyResult
                    {
                        Result = false,
                        Message = "Mã OTP không hợp lệ.",
                    };
                }
                else 
                {
                    if (otpRecord.ExpiredDate < DateTime.Now)
                    {
                        SendOtpAsync(Email, "", OtpType);
                        return new OtpVerifyResult
                        {
                            Result = false,
                            Message = "Mã OTP đã hết hạn, mã OTP mới đã được gửi lại trong email",
                        };
                    }
                }
                otpRecord.IsDelete = 1;
                otpRecord.UpdatedAt = DateTime.Now;
                await _otpRepository.UpdateAsync(otpRecord);
                _otpRepository.SaveChangesAsync();
                return new OtpVerifyResult
                {
                    Result = true,
                    Message = "Xác thực mã OTP thành công.",
                };
            }
            catch (Exception ex)
            {
                return new OtpVerifyResult
                {
                    Result = false,
                    Message = "Đã có lỗi xảy ra trong quá trình xác thực mã OTP.",
                };
            }
        }
    }
}
