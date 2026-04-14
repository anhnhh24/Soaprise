using Domain.RequestDTO;
using Domain.ResponseDTO;

namespace Application.IService
{
    public interface IOrderService
    {
        Task<BaseResponseDTO<OrderDTO>> CreateOrderAsync(OrderCreateDTO request);
        Task<BaseResponseDTO<OrderDTO>> GetByIdAsync(Guid orderId);
        Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetByUserAsync(Guid userId);
        Task<BaseResponseDTO<bool>> UpdateOrderStatusAsync(Guid orderId, string newStatus);
        Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetAllOrderAsync();
    }
}