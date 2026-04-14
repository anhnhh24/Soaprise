using Application.IService;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _shoppingCartService;
        public ShoppingCartController(IShoppingCartService shoppingCartService  )
        {
            _shoppingCartService = shoppingCartService;
        }
        [Authorize]
        [HttpPost]
        public async Task<BaseResponseDTO<string>> AddToCart([FromBody] AddToCartRequestDTO cart)
        {
            var response = await _shoppingCartService.AddToCartAync(cart);
            return response;
                                                                                                                  }
        [Authorize]
        [HttpDelete("{cartId:guid}")]
        public async Task<BaseResponseDTO<bool>> RemoveFromCart(Guid cartId)
        {
            var response = await _shoppingCartService.RemoveFromCartAsync(cartId);
            return response;
        }
        [Authorize]
        [HttpGet("{userId:guid}")]
        public async Task<BaseResponseDTO<List<ShoppingCartResponseDTO>>> GetCartByUserId(Guid userId)
        {
            var response = await _shoppingCartService.GetCartByUserIdAsync(userId);
            return response;
        }
        [Authorize]
        [HttpPut("{cartId:guid}")]
        public async Task<BaseResponseDTO<string>> UpdateToCart(Guid cartId, [FromBody] UpdateCartRequestDTO cart)
        {
            var response = await _shoppingCartService.UpdateToCartAsync(cartId, cart);
            return response;
        }
    }
}
