using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IService
{
    public interface IShoppingCartService
    {
        Task<BaseResponseDTO<string>> AddToCartAync(AddToCartRequestDTO cart);
        Task<BaseResponseDTO<bool>> RemoveFromCartAsync(Guid cartId);
        Task<BaseResponseDTO<List<ShoppingCartResponseDTO>>> GetCartByUserIdAsync(Guid userId);
        Task<BaseResponseDTO<string>> UpdateToCartAsync(Guid cartId, UpdateCartRequestDTO cart);
    }
}
