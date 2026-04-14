using Domain.ResponseDTO;

namespace Application.IService
{
    public interface IAddressService
    {
        Task<BaseResponseDTO<IEnumerable<WardDTO>>> GetWardsByProvinceAsync(string Code);
        Task<BaseResponseDTO<IEnumerable<ProvinceDTO>>> GetAllProvinceAsync();
    }
}
