using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Http;

namespace Application.IService
{
    public interface ICategoryService
    {
        Task<BaseResponseDTO<IEnumerable<CategoryResponseDTO>>> GetListAsync();
        Task<BaseResponseDTO<CategoryResponseDTO>> GetByIdAsync(Guid id);
        Task<BaseResponseDTO<CategoryResponseDTO>> AddAsync(CategoryResponseDTO category);
        Task<BaseResponseDTO<CategoryResponseDTO>> UpdateAsync(Guid id, UpdateCategoryRequestDTO request);
        Task<BaseResponseDTO<bool>> DeleteAsync(Guid id);
    }
}
