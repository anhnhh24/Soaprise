using Application.IService;
using Application.Token;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserAddressService _userAddressService;
        private readonly ITokenService _tokenService;
        public UserController(IUserService userService, ITokenService tokenService, IUserAddressService userAddressService)
        {
            _userService = userService;
            _tokenService = tokenService;
            _userAddressService = userAddressService;
        }
        [HttpGet()]
        [Authorize]
        public async Task<BaseResponseDTO<UsersWithTotalCountDTO>> GetAllUsers([FromQuery] PageRequestDto page)
        {
            var response = await _userService.GetAllAsync(page);
            return response;
        }
        [HttpGet("{id}")]
        [Authorize]
        public async Task<BaseResponseDTO<UserResponseDTO>> UserProfile(Guid id)
        {
            var response = await _userService.GetByIdAsync(id);
            return response;
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> UpdateUserProfile([FromBody] UserUpdateRequestDTO request)
        {
            var response = await _userService.UpdateAsync(request);
            return response;
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> DeleteUser(Guid id)
        {
            var response = await _userService.DeleteAsync(id);
            return response;
        }

        [HttpPost("{id}/upload")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> UploadAvatar(Guid id, IFormFile Image)
        {
            var response = await _userService.UploadAvartar(id, Image);
            return response;
        }
        [HttpPost()]
        public async Task<BaseResponseDTO<bool>> AddUser([FromBody] RegisterRequestDTO userDto)
        {
            var response = await _userService.AddAsync(userDto);
            return response;
        }
        [HttpGet("address")]
        [Authorize]
        public async Task<BaseResponseDTO<IEnumerable<UserAddressDTO>>> GetUserAddressByUserId([FromQuery] Guid Id)
        {
            var response = await _userAddressService.GetUserAddressesAsync(Id);
            return response;
        }
        [HttpPost("address")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> CreateUserAddress([FromBody] UserAddressCreateDTO request)
        {
            var response = await _userAddressService.CreateUserAddressAsync(request);
            return response;
        }
        [HttpPut("address/default")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> SetDefaultAddress([FromQuery] Guid userId, [FromQuery] Guid addressId)
        {
            var response = await _userAddressService.SetDefaultAddressAsync(userId, addressId);
            return response;
        }
        [HttpPut("address/{addressId}")]
        [Authorize]
        public async Task<BaseResponseDTO<bool>> UpdateUserAddress([FromQuery] Guid userId, [FromQuery] Guid addressId, [FromBody] UserAddressCreateDTO request)
        {
            var response = await _userAddressService.UpdateUserAddressAsync(userId, addressId, request);
            return response;
        }
    }
}
