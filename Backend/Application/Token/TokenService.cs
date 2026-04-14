using Application.Redis;
using Domain.Models;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Token
{
    public class TokenService : ITokenService
    {
        private readonly IRepository<Usertoken> _userTokenRepository;
        private readonly IConfiguration _configuration;
        private readonly IRedisService _redisService;
        public TokenService(IConfiguration configuration, IRepository<Usertoken> userTokenRepository, IRedisService redisService)
        {
            _configuration = configuration;
            _userTokenRepository = userTokenRepository;
            _redisService = redisService;
        }
        public Task<string> CreateAccessTokenAsync(User user)
        {
            var secretKey = _configuration["JWT:Secret"];
            var issuer = _configuration["JWT:ValidIssuer"];
            var audience = _configuration["JWT:ValidAudience"];
            var tokenValidityInHours = int.TryParse(_configuration["JWT:TokenValidityInHours"], out int hours) ? hours : 8;

            var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.UserName), // Replaced JwtClaimTypes.Name with ClaimTypes.Name
                    new(ClaimTypes.Email, user.Email), // Replaced JwtClaimTypes.Email with ClaimTypes.Email
                    new(ClaimTypes.GivenName, user.FullName),
                };
            if (!string.IsNullOrEmpty(user.Role?.RoleName))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role.RoleName));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)); 

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddHours(tokenValidityInHours),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(securityToken);

            return Task.FromResult(tokenString);
        }

        public async Task<string> CreateRefreshTokenAsync(User user)
        {
            var refreshTokenValidity = int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int validity) ? validity : 7;
    
            // Check existing token by UserId first
            var userTokenKey = $"user_refresh_token:{user.Id}";
            var existingToken = await _redisService.Get(userTokenKey);

            if (!string.IsNullOrEmpty(existingToken))
            {
                var userTokenDto = System.Text.Json.JsonSerializer.Deserialize<UserTokenResponseDTO>(existingToken);
                if (userTokenDto != null && userTokenDto.UserId == user.Id)
                {
                    Console.WriteLine($"Found existing token in Redis for user: {user.Id}");
                    // Ensure token key also exists
                    var tokenKey = $"user_refresh_token:{userTokenDto.RefreshToken}";
                    var tokenExists = await _redisService.Get(tokenKey);
                    if (string.IsNullOrEmpty(tokenExists))
                    {
                        await _redisService.Set(tokenKey, existingToken, TimeSpan.FromDays(refreshTokenValidity));
                        Console.WriteLine($"Added missing token key: {tokenKey}");
                    }
                    return userTokenDto.RefreshToken;
                }
            }

            // Check database for existing token
            var dbToken = await _userTokenRepository.GetOneAsync(
                t => t.UserId == user.Id && t.ExpiredDate > DateTime.Now && t.IsDelete == 0
            );

            if (dbToken != null && !string.IsNullOrEmpty(dbToken.Token))
            {
                var userTokenDto = new UserTokenResponseDTO
                {
                    RefreshToken = dbToken.Token,
                    UserId = user.Id,
                    UserName = user.UserName,
                    Role = user.Role?.RoleName
                };
                var serialized = System.Text.Json.JsonSerializer.Serialize(userTokenDto);
                
                // Store with BOTH keys - UserId and RefreshToken
                await _redisService.Set(userTokenKey, serialized, TimeSpan.FromDays(refreshTokenValidity));
                await _redisService.Set($"user_refresh_token:{dbToken.Token}", serialized, TimeSpan.FromDays(refreshTokenValidity));
                
                Console.WriteLine($"Stored existing DB token in Redis with both keys: {user.Id} and {dbToken.Token}");
                return dbToken.Token;
            }

            // Create new token
            var refreshToken = Guid.NewGuid().ToString();
            var userTokenDtoNew = new UserTokenResponseDTO
            {
                RefreshToken = refreshToken,
                UserId = user.Id,
                UserName = user.UserName,
                Role = user.Role?.RoleName
            };
            var serializedNew = System.Text.Json.JsonSerializer.Serialize(userTokenDtoNew);

            // Store with BOTH keys - UserId and RefreshToken
            await _redisService.Set(userTokenKey, serializedNew, TimeSpan.FromDays(refreshTokenValidity));
            await _redisService.Set($"user_refresh_token:{refreshToken}", serializedNew, TimeSpan.FromDays(refreshTokenValidity));

            var refreshTokenEntity = new Usertoken
            {
                Token = refreshToken,
                UserId = user.Id,
                CreateAt = DateTime.Now,
                ExpiredDate = DateTime.Now.AddDays(refreshTokenValidity),
            };

            await _userTokenRepository.AddAsync(refreshTokenEntity);
            Console.WriteLine($"Created new token and stored in Redis with both keys: {user.Id} and {refreshToken}");
    
            return refreshToken;
        }
        public async Task<ClaimsPrincipal?> ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var secretKey = _configuration["JWT:Secret"];
            var issuer = _configuration["JWT:ValidIssuer"];
            var audience = _configuration["JWT:ValidAudience"];

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                var principal = tokenHandler.ValidateToken(token, validationParams, out SecurityToken validatedToken);

                // Đảm bảo token là JWT hợp lệ
                if (validatedToken is not JwtSecurityToken jwtToken ||
                    !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch (SecurityTokenExpiredException)
            {
                Console.WriteLine("❌ Token đã hết hạn");
                return null;
            }
            catch (SecurityTokenException ex)
            {
                Console.WriteLine($"❌ Token không hợp lệ: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi validate token: {ex.Message}");
                return null;
            }
        }


    }
}
