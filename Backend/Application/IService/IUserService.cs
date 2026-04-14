using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Http;

namespace Application.IService
{
    public interface IUserService
    {
        Task<BaseResponseDTO<UserResponseDTO>> GetByIdAsync(Guid Id);
        Task<BaseResponseDTO<bool>> UpdateAsync(UserUpdateRequestDTO request);
        Task<BaseResponseDTO<bool>> DeleteAsync(Guid Id);
        Task<BaseResponseDTO<UsersWithTotalCountDTO>> GetAllAsync(PageRequestDto page);
        Task<BaseResponseDTO<bool>> UploadAvartar(Guid Id, IFormFile Image);
        Task<BaseResponseDTO<bool>> AddAsync(RegisterRequestDTO userDto);
    }
}
