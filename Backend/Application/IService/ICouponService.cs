using Domain.RequestDTO;
using Domain.ResponseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IService
{
    public interface ICouponService
    {
        Task<BaseResponseDTO<IEnumerable<CouponResponseDTO>>> GetListAsync();
        Task<BaseResponseDTO<CouponResponseDTO>> GetByIdAsync(Guid id);
        Task<BaseResponseDTO<CouponResponseDTO>> GetByCodeAsync(string code);
        Task<BaseResponseDTO<CouponResponseDTO>> AddAsync(CreateCouponRequestDTO request);
        Task<BaseResponseDTO<CouponResponseDTO>> UpdateAsync(Guid id, UpdateCouponRequestDTO request);
        Task<BaseResponseDTO<bool>> DeleteAsync(Guid id);
    }
}
