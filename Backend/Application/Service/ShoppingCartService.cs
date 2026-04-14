using Application.IService;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using File = Domain.Models.File;

namespace Application.Service
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IRepository<ShoppingCart> _shoppingCartRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductVariant> _productVariantRepository;
        private readonly IConverter<ShoppingCart, ShoppingCartDTO> _shoppingCartConverter;
        private readonly IRepository<File> _fileRepository;
        public ShoppingCartService(IRepository<ShoppingCart> shoppingCartRepository, IRepository<Product> productRepository, IRepository<ProductVariant> productVariantRepository, IConverter<ShoppingCart, ShoppingCartDTO> converter, IRepository<File> repository)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _productRepository = productRepository;
            _productVariantRepository = productVariantRepository;
            _shoppingCartConverter = converter;
            _fileRepository = repository;
        }
        public async Task<BaseResponseDTO<string>> AddToCartAync(AddToCartRequestDTO cart)
        {
            try
            {
                if (cart.ProductId == Guid.Empty)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 400,
                        Message = "ProductId không hợp lệ",
                        Data = null
                    };
                }
                if (cart.Quantity <= 0)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 400,
                        Message = "Số lượng phải lớn hơn 0",
                        Data = null
                    };
                }

                var userCart = (await GetCartByUserIdAsync(cart.UserId)).Data?
                    .FirstOrDefault(s => s.VariantId == (cart.VariantId ?? Guid.Empty));

                var product = await _productRepository.GetByIdAsync(cart.ProductId);
                if (product == null)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 400,
                        Message = "Không tìm thấy sản phẩm",
                        Data = null
                    };
                }

                if (userCart != null)
                {
                    userCart.Quantity += cart.Quantity;
                    var existingCart = await _shoppingCartRepository.GetByIdAsync(userCart.Id);
                    if (existingCart != null)
                    {
                        existingCart.Quantity = userCart.Quantity;
                        existingCart.UpdatedAt = DateTime.UtcNow;
                        await _shoppingCartRepository.UpdateAsync(existingCart);
                        return new BaseResponseDTO<string>
                        {
                            Status = 200,
                            Message = "Cập nhật giỏ hàng thành công",
                            Data = null
                        };
                    }
                }
                    var newCart = new ShoppingCart
                    {
                        Id = Guid.NewGuid(),
                        UserId = cart.UserId,
                        ProductId = cart.ProductId,
                        VariantId = cart.VariantId ?? Guid.Empty,
                        Quantity = cart.Quantity,
                        AddedAt = cart.AddedAt,
                        UpdatedAt = cart.UpdatedAt
                    };
                    await _shoppingCartRepository.AddAsync(newCart);
                    return new BaseResponseDTO<string>
                    {
                        Status = 200,
                        Message = "Thêm thành công",
                        Data = null
                    };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<string>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };    
            }
        
        }

        public async Task<BaseResponseDTO<List<ShoppingCartResponseDTO>>> GetCartByUserIdAsync(Guid userId)
        {
            var carts = await _shoppingCartRepository.GetListAsync(c => c.UserId == userId);
            if (carts == null)
            {
                return new BaseResponseDTO<List<ShoppingCartResponseDTO>>
                {
                    Status = 404,
                    Message = "Giỏ hàng trống",
                    Data = null
                };
            }
            var productIds = carts.Select(c => c.ProductId).ToList();
            var images = await _fileRepository.GetListAsync(i => productIds.Contains(i.UploadedBy ?? Guid.Empty));
            var variantIds = carts.Select(c => c.VariantId).ToList();
            var variants = await _productVariantRepository.GetListAsync(v => variantIds.Contains(v.Id));
            return new BaseResponseDTO<List<ShoppingCartResponseDTO>>
            {
                Status = 200,
                Message = "Lấy giỏ hàng thành công",
                Data = carts.Select(c => new ShoppingCartResponseDTO
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    ProductId = c.ProductId,
                    VariantId = c.VariantId,
                    Quantity = c.Quantity,
                    AddedAt = c.AddedAt,
                    UpdatedAt = c.UpdatedAt,
                    ImageUrl = images.FirstOrDefault(i => i.UploadedBy == c.ProductId)?.FilePath,
                    VariantsName = variants.FirstOrDefault(v => v.Id == c.VariantId)?.VariantName,
                    VariantSku = variants.FirstOrDefault(v => v.Id == c.VariantId)?.VariantSku,
                    VariantPrice = variants.FirstOrDefault(v => v.Id == c.VariantId)?.Price ?? 0
                }).ToList()
            };
        }



        public async Task<BaseResponseDTO<bool>> RemoveFromCartAsync(Guid cartId)
        {
            if (cartId == Guid.Empty)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 400,
                    Message = "Lỗi không thể xóa được. Vui lòng thử lại",
                    Data = false
                };
            }
            var existingCart = _shoppingCartRepository.GetByIdAsync(cartId);
            if (existingCart == null)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "Giỏ hàng không tồn tại",
                    Data = false
                };
            }
            await _shoppingCartRepository.DeleteAsync(existingCart.Result);
            return new BaseResponseDTO<bool>
            {
                Status = 200,
                Message = "Xóa giỏ hàng thành công",
                Data = true
            };
        }

        public async Task<BaseResponseDTO<string>> UpdateToCartAsync(Guid cartId, UpdateCartRequestDTO cart)
        {
            try
            {
                var existingCart = await _shoppingCartRepository.GetByIdAsync(cartId);
                if (existingCart == null)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 404,
                        Message = "Giỏ hàng không tồn tại",
                        Data = null
                    };
                }

                existingCart.Quantity = cart.Quantity;
                existingCart.UpdatedAt = DateTime.UtcNow;
                await _shoppingCartRepository.UpdateAsync(existingCart);

                return new BaseResponseDTO<string>
                {
                    Status = 200,
                    Message = "Cập nhật giỏ hàng thành công",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<string>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
