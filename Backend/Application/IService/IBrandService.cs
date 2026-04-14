using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Http;

namespace Application.IService
{
    public interface IBrandService
    {
        Task<BaseResponseDTO<BrandResponseDTO>> CreateBrandAsync(CreateBrandRequestDTO request);
        Task<BaseResponseDTO<BrandResponseDTO>> GetBrandByIdAsync(Guid id);
        Task<BaseResponseDTO<BrandResponseDTO>> UpdateBrandAsync(Guid id, UpdateBrandRequestDTO request);
        Task<BaseResponseDTO<bool>> DeleteBrandAsync(Guid id); 
        Task<BaseResponseDTO<IEnumerable<BrandResponseDTO>>> GetAllBrandsAsync();
        Task<BaseResponseDTO<string>> UploadLogoAsync(Guid brandId, IFormFile logo);
    }
}
