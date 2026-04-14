using Application.IService;
using Domain.ResponseDTO;
using Domain.RequestDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET api/order
        [HttpGet]
        public async Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetAll()
        {
            return await _orderService.GetAllOrderAsync();
        }

        // Optional: keep other endpoints if not already added
        [HttpPost]
        public async Task<BaseResponseDTO<OrderDTO>> Create([FromBody] OrderCreateDTO request)
        {
            if (request.UserId == Guid.Empty)
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    return new BaseResponseDTO<OrderDTO>
                    {
                        Status = 401,
                        Message = "Unauthorized",
                        Data = null
                    };
                }
                request.UserId = userId;
            }
            return await _orderService.CreateOrderAsync(request);
        }

        [HttpGet("{orderId:guid}")]
        public async Task<BaseResponseDTO<OrderDTO>> GetById(Guid orderId)
        {
            return await _orderService.GetByIdAsync(orderId);
        }

        [HttpGet("me")]
        public async Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetMyOrders()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return new BaseResponseDTO<IEnumerable<OrderDTO>>
                {
                    Status = 401,
                    Message = "Unauthorized",
                    Data = null
                };
            }
            return await _orderService.GetByUserAsync(userId);
        }

        [HttpPut("{orderId:guid}/status")]
        public async Task<BaseResponseDTO<bool>> UpdateStatus(Guid orderId, [FromBody] string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 400,
                    Message = "New status is required.",
                    Data = false
                };
            }
            return await _orderService.UpdateOrderStatusAsync(orderId, newStatus);
        }
    }
}