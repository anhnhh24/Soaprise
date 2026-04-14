using Application.IService;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        public AuthenticationController(IAuthenticationService authenticationService, IConfiguration configuration, IUserService userService)
        {
            _authenticationService = authenticationService;
            _configuration = configuration;
            _userService = userService;
        }
        [HttpPost("login")]
        public async Task<BaseResponseDTO<LoginResponseDTO>> Login([FromBody] LoginRequestDTO loginDto)
        {
            var response = await _authenticationService.Login(loginDto);

            if (response.Status != 200)
            {
                return (response);
            }

            var accessToken = response.Data?.AccessToken;
            var refreshToken = response.Data?.RefreshToken;

            var accessTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(int.TryParse(_configuration["JWT:TokenValidityInHours"], out int hours) ? hours : 8),
                Path = "/"
            };

            var refreshTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int validity) ? validity : 7),
                Path = "/"
            };

            Response.Cookies.Append("accessToken", accessToken, accessTokenCookieOptions);
            Response.Cookies.Append("refreshToken", refreshToken, refreshTokenCookieOptions);

            return (new BaseResponseDTO<LoginResponseDTO>
            {
                Status = 200,
                Message = "Login successfully.",
                Data = null
            });
        }
        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if(string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new BaseResponseDTO<string>
                {
                    Status = 401,
                    Message = "No refresh token found.",
                    Data = null
                });
            }
            else
            {
                var result = await _authenticationService.RefreshToken(new RefreshTokenRequestDTO { RefreshToken = refreshToken });
                if (result.Status != 200)
                {
                    return Unauthorized(new BaseResponseDTO<string>
                    {
                        Status = 401,
                        Message = "Invalid refresh token.",
                        Data = null
                    });
                }

                Response.Cookies.Delete("refreshToken");
                Response.Cookies.Delete("accessToken");
                return Ok(new BaseResponseDTO<string>
                {
                    Status = 200,
                    Message = "Logged out successfully.",
                    Data = null
                });

            }
        }
        [HttpPost("refresh-token")]
        public async Task<BaseResponseDTO<LoginResponseDTO>> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            var request = new RefreshTokenRequestDTO
            {
                RefreshToken = refreshToken
            };

            if (string.IsNullOrEmpty(refreshToken))
            {
                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 401,
                    Message = "Refresh token is missing.",
                    Data = null
                };
            }

            var response = await _authenticationService.RefreshToken(request);

            if (response.Status != 200 || response.Data == null)
            {
                return new BaseResponseDTO<LoginResponseDTO>
                {
                    Status = 401,
                    Message = "Refresh token is invalid or expired",
                    Data = null
                };
            }

            var newAccessToken = response.Data.AccessToken;
            var RefreshToken = response.Data.RefreshToken;

            var accessTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(int.TryParse(_configuration["JWT:TokenValidityInHours"], out int hours) ? hours : 8),
                Path = "/"
            };
            var refreshTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int validity) ? validity : 7),
                Path = "/"
            };
            Response.Cookies.Append("accessToken", newAccessToken, accessTokenCookieOptions);
            Response.Cookies.Append("refreshToken", RefreshToken, refreshTokenCookieOptions);
            return (new BaseResponseDTO<LoginResponseDTO>
            {
                Status = 200,
                Message = "Token refreshed successfully.",
                Data = null
            });
        }
        [HttpPost("register")]
        public async Task<BaseResponseDTO<bool>> Register([FromBody] RegisterRequestDTO registerDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return new BaseResponseDTO<bool>
                {
                    Status = 400,
                    Message = string.Join("|", errors),
                    Data = false
                };
            }
            var response = await _authenticationService.Register(registerDto);
            return response;
        }
        [HttpPost("verify-account")]
        public async Task<ActionResult<BaseResponseDTO<bool>>> ConfirmEmail([FromBody] ConfirmAccountRequestDTO confirmEmailDto)
        {
           var response = _authenticationService.ConfirmAccount(confirmEmailDto);
           return await response;
        }
        [HttpGet("me")]
        [Authorize]
        public async Task<BaseResponseDTO<UserResponseDTO>> Me()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return new BaseResponseDTO<UserResponseDTO>
                {
                    Status = 401,
                    Message = "Unauthorized",
                    Data = null
                };
            }
           var result = await _userService.GetByIdAsync(userId);
            return result;
        }
        [HttpPost("forgot-password")]
        public async Task<BaseResponseDTO<bool>> ForgotPassword([FromBody] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 400,
                    Message = "Email is required.",
                    Data = false
                };
            }
            var response = await _authenticationService.ForgotPassword(email);
            return response;
        }
        [HttpPost("resend-otp")]
        public async Task<BaseResponseDTO<bool>> ResendOtp([FromBody] string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 400,
                    Message = "Email is required.",
                    Data = false
                };
            }
            var response = await _authenticationService.ResendOtp(username);
            return response;
        }
        [HttpPut("{id}/change-password")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> ChangePassword(Guid id, [FromBody] string newPassword)
        {
            var response = await _authenticationService.ChangePasswordAsync(newPassword, id);
            return response;
        }

    }
}

