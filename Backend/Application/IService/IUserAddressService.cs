using Domain.RequestDTO;
using Domain.ResponseDTO;

namespace Application.IService
{
    public interface IUserAddressService
    {
        Task<BaseResponseDTO<bool>> CreateUserAddressAsync(UserAddressCreateDTO request);
        Task<BaseResponseDTO<IEnumerable<UserAddressDTO>>> GetUserAddressesAsync(Guid userId);
        Task<BaseResponseDTO<bool>> SetDefaultAddressAsync(Guid userId,  Guid addressId);
        Task<BaseResponseDTO<bool>> DeleteUserAddressAsync(Guid addressId);
        Task<BaseResponseDTO<UserAddressDTO>> GetUserAddressByIdAsync(Guid userId, Guid addressId);
        Task<BaseResponseDTO<bool>> UpdateUserAddressAsync(Guid userId, Guid addressId, UserAddressCreateDTO request);
    }
}
