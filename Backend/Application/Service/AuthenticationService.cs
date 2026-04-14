using Application.Email;
using Application.IService;
using Application.OTP;
using Application.Redis;
using Application.Token;
using Domain.Enums;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private IRepository<User> _userRepository;
        private IRepository<Usertoken> _userTokenRepository;
        private IRepository<Role> _roleRepository;
        private readonly ITokenService _tokenService;
        private readonly IUserService _userService;
        private readonly IRedisService _redisService;
        private readonly IOtpService _otpService;
        public AuthenticationService(IRepository<User> userRepository, IRepository<Usertoken> userTokenRepository, ITokenService tokenService, IRedisService redisService, IRepository<Role> roleRepository, IUserService userService, IOtpService otpService)
        {
            _userRepository = userRepository;
            _userTokenRepository = userTokenRepository;
            _tokenService = tokenService;
            _redisService = redisService;
            _roleRepository = roleRepository;
            _userService = userService;
            _otpService = otpService;
        }

        public async Task<BaseResponseDTO<LoginResponseDTO>> Login(LoginRequestDTO request)
        {
            try
            {
                var user = await _userRepository.GetOneAsync(
                    f => f.UserName == request.LoginUsername,
                    include: q => q.Include(u => u.Role)
                );
                if (user == null)
                {
                    return new BaseResponseDTO<LoginResponseDTO>
                    {
                        Status = 404,
                        Message = "Username does not exist, please try again.",
                        Data = null
                    };
                }
                var passwordHasher = new PasswordHasher<User>();
                var verificationResult = passwordHasher.VerifyHashedPassword(
                    user, user.PasswordHash ?? "", request.LoginPassword);

                Console.WriteLine(verificationResult);
                if (verificationResult != PasswordVerificationResult.Success)
                {
                    return new BaseResponseDTO<LoginResponseDTO>
                    {
                        Status = 401,
                        Message = "Password does not match, please try again.",
                        Data = null
                    };
                }


                if (user.IsActive != true)
                {
                    return new BaseResponseDTO<LoginResponseDTO>
                    {
                        Status = 400,
                        Message = "Please verify your account now",
                        Data = null
                    };
                }

                var accessToken = await _tokenService.CreateAccessTokenAsync(user);
                var refreshToken = await _tokenService.CreateRefreshTokenAsync(user);

                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 200,
                    Message = "Login successfully.",
                    Data = new LoginResponseDTO
                    {
                        AccessToken = accessToken,
                        RefreshToken = refreshToken
                    }
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 500,
                    Message = "An error occurred during login: " + ex.Message,
                    Data = null
                };
            }
        }
        public async Task<BaseResponseDTO<bool>> ResendOtp(string username)
        {
            try
            {
                var user = await _userRepository.GetOneAsync(u => u.UserName == username);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "Email does not exist.",
                        Data = false
                    };
                }

                var otpResult = await _otpService.SendOtpAsync(user.Email, user.UserName, OtpType.EmailVerification);
                if (!otpResult)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "Failed to resend OTP. Please try again.",
                        Data = false
                    };
                }

                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "OTP has been resent to your email.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = "An error occurred: " + ex.Message,
                    Data = false
                };
            }
        }

        public async Task<BaseResponseDTO<LoginResponseDTO>> RefreshToken(RefreshTokenRequestDTO request)
        {
            try
            {
                var cachedValue = await _redisService.Get($"user_refresh_token:{request.RefreshToken}");
                if (cachedValue != null)
                {
                    var userTokenCached = System.Text.Json.JsonSerializer.Deserialize<UserTokenResponseDTO>(cachedValue);
                    if (userTokenCached != null && userTokenCached.RefreshToken == request.RefreshToken)
                    {
                        var userDB = await _userRepository.GetByIdAsync(
                            userTokenCached.UserId,
                            include: q => q.Include(u => u.Role)
                        );

                        if (userDB == null)
                        {
                            return new BaseResponseDTO<LoginResponseDTO>
                            {
                                Status = 404,
                                Message = "User not found.",
                                Data = null
                            };
                        }
                        var accessToken = await _tokenService.CreateAccessTokenAsync(userDB);
                        var refreshToken = await _tokenService.CreateRefreshTokenAsync(userDB);
                        return new BaseResponseDTO<LoginResponseDTO>
                        {
                            Status = 200,
                            Message = "Token refreshed successfully.",
                            Data = new LoginResponseDTO
                            {
                                AccessToken = accessToken,
                                RefreshToken = refreshToken
                            }
                        };
                    }
                }

                var userToken = await _userTokenRepository.GetOneAsync(x => x.Token == request.RefreshToken);
                if (userToken == null || userToken.ExpiredDate < DateTime.Now || userToken.UserId == null)
                {
                    return new BaseResponseDTO<LoginResponseDTO>
                    {
                        Status = 401,
                        Message = "Refresh token is invalid or expired",
                        Data = null
                    };
                }
                var userDb = await _userRepository.GetByIdAsync(
                    userToken.UserId,
                    include: q => q.Include(u => u.Role)
                );

                if (userDb == null)
                {
                    return new BaseResponseDTO<LoginResponseDTO>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = null
                    };
                }
                var accessTokenDb = await _tokenService.CreateAccessTokenAsync(userDb);
                var refreshTokenDb = await _tokenService.CreateRefreshTokenAsync(userDb);
                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 200,
                    Message = "Token refreshed successfully.",
                    Data = new LoginResponseDTO
                    {
                        AccessToken = accessTokenDb,
                        RefreshToken = refreshTokenDb
                    }
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 500,
                    Message = "An error occurred during token refresh: " + ex.Message,
                    Data = null
                };
            }
        }

        public async Task<BaseResponseDTO<bool>> Register(RegisterRequestDTO request)
        {
            try
            {
                var existingUser = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.UserName == request.UserName);
                if (existingUser != null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 400,
                        Message = "Username already exists, please choose another.",
                        Data = false
                    };
                }
                var existingEmail = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Email == request.Email);
                if (existingEmail != null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 400,
                        Message = "Email already exists, please choose another.",
                        Data = false
                    };
                }
                var result = _userService.AddAsync(request).Result.Data;
                if (result == false)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "An error occurred during registration.",
                        Data = false
                    };
                }
                _otpService.SendOtpAsync(request.Email, request.UserName, OtpType.EmailVerification).Wait();
                return new BaseResponseDTO<bool>
                {
                    Status = 201,
                    Message = "Đăng ký thành công, hãy kích hoạt tài khoản của bạn.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = "An error occurred during registration: ",
                    Data = false
                };
            }
        }
        public async Task<BaseResponseDTO<bool>> ConfirmAccount(ConfirmAccountRequestDTO request)
        {
            try
            {
                var user = await _userRepository.GetOneAsync(filter: f => f.UserName == request.ConfirmUsername);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "Email không tồn tại, vui lòng thử lại.",
                        Data = false
                    };
                }
                else
                {
                    if (user.EmailVerified == true)
                    {
                        return new BaseResponseDTO<bool>
                        {
                            Status = 400,
                            Message = "Email đã được xác thực, vui lòng đăng nhập.",
                            Data = false
                        };
                    }
                }
                var verifyResult = await _otpService.VerifyOtpAsync(user.Email, request.ConfirmCode, OtpType.EmailVerification);
                if (!verifyResult.Result)
                    return new BaseResponseDTO<bool>
                    {
                        Status = 400,
                        Message = verifyResult.Message,
                        Data = false
                    };
                user.IsActive = true;
                user.EmailVerified = true;
                await _userRepository.UpdateAsync(user);
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "Xác nhận email thành công.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = "An error occurred during email confirmation: " + ex.Message,
                    Data = false
                };

            }
        }

        public async Task<BaseResponseDTO<bool>> ForgotPassword(string email)
        {
            try
            {
                var user = await _userRepository.GetOneAsync(u => u.Email == email);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "Email does not exist.",
                        Data = false
                    };
                }

                var otpResult = await _otpService.SendOtpAsync(email, user.UserName, OtpType.PasswordReset);
                if (!otpResult)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "Failed to send reset code. Please try again.",
                        Data = false
                    };
                }
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "Password reset code sent to your email.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = "An error occurred: " + ex.Message,
                    Data = false
                };
            }
        }

        public async Task<BaseResponseDTO<bool>> ChangePasswordAsync(string newPassword, Guid Id)
        {
            try
            {
                var user = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Id == Id);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = false
                    };
                }
                var passwordHasher = new PasswordHasher<User>();
                user.PasswordHash = passwordHasher.HashPassword(user, newPassword);
                await _userRepository.UpdateAsync(user);
                await _userRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "Password changed successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"An error occurred while changing the password: {ex.Message}",
                    Data = false
                };
            }


        }
    }
}
