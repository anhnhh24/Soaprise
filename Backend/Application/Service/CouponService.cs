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

namespace Application.Service
{
    public class CouponService : ICouponService
    {
        private readonly IRepository<Coupon> _couponRepository;
        private readonly IConverter<Coupon, CouponResponseDTO> _converter;

        public CouponService(
            IRepository<Coupon> couponRepository,
            IConverter<Coupon, CouponResponseDTO> converter)
        {
            _couponRepository = couponRepository;
            _converter = converter;
        }

        public async Task<BaseResponseDTO<CouponResponseDTO>> AddAsync(CreateCouponRequestDTO request)
        {
            var exists = await _couponRepository.GetOneAsync(c => c.CouponCode == request.CouponCode);
            if (exists != null)
            {
                return new BaseResponseDTO<CouponResponseDTO>
                {
                    Status = 400,
                    Message = "Coupon code already exists",
                };
            }

            var coupon = new Coupon
            {
                Id = Guid.NewGuid(),
                CouponCode = request.CouponCode,
                CouponName = request.CouponName,
                Description = request.Description,
                CouponType = request.CouponType,
                DiscountValue = request.DiscountValue,
                MinOrderAmount = request.MinOrderAmount,
                MaxDiscountAmount = request.MaxDiscountAmount,
                UsageLimit = request.UsageLimit,
                UsageLimitPerUser = request.UsageLimitPerUser,
                UsageCount = 0, // Khởi tạo
                ValidFrom = request.ValidFrom,
                ValidTo = request.ValidTo,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _couponRepository.AddAsync(coupon);
            await _couponRepository.SaveChangesAsync();

            var dto = _converter.ToDTO(coupon);
            return new BaseResponseDTO<CouponResponseDTO>
            {
                Status = 201,
                Message = "Coupon created successfully",
                Data = dto
            };
        }

        public async Task<BaseResponseDTO<bool>> DeleteAsync(Guid id)
        {
            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "Coupon not found",
                    Data = false
                };
            }

            await _couponRepository.DeleteAsync(coupon);
            await _couponRepository.SaveChangesAsync();

            return new BaseResponseDTO<bool>
            {
                Status = 200,
                Message = "Coupon deleted successfully",
                Data = true
            };
        }

        public async Task<BaseResponseDTO<CouponResponseDTO>> GetByIdAsync(Guid id)
        {
            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
            {
                return new BaseResponseDTO<CouponResponseDTO>
                {
                    Status = 404,
                    Message = "Coupon not found"
                };
            }

            var dto = _converter.ToDTO(coupon);
            return new BaseResponseDTO<CouponResponseDTO>
            {
                Status = 200,
                Message = "Success",
                Data = dto
            };
        }

        public async Task<BaseResponseDTO<CouponResponseDTO>> GetByCodeAsync(string code)
        {
            var coupon = await _couponRepository.GetOneAsync(c => c.CouponCode == code);
            if (coupon == null)
            {
                return new BaseResponseDTO<CouponResponseDTO>
                {
                    Status = 404,
                    Message = "Coupon not found"
                };
            }
            var dto = _converter.ToDTO(coupon);
            return new BaseResponseDTO<CouponResponseDTO>
            {
                Status = 200,
                Message = "Success",
                Data = dto
            };
        }


        public async Task<BaseResponseDTO<IEnumerable<CouponResponseDTO>>> GetListAsync()
        {
            var coupons = await _couponRepository.GetListAsync();
            var dtoList = _converter.ToListDTO(coupons);

            return new BaseResponseDTO<IEnumerable<CouponResponseDTO>>
            {
                Status = 200,
                Message = "Get coupon list successfully",
                Data = dtoList
            };
        }

        public async Task<BaseResponseDTO<CouponResponseDTO>> UpdateAsync(Guid id, UpdateCouponRequestDTO request)
        {
            var coupon = await _couponRepository.GetByIdAsync(id);
            if (coupon == null)
            {
                return new BaseResponseDTO<CouponResponseDTO>
                {
                    Status = 404,
                    Message = "Coupon not found"
                };
            }

            bool hasChanges = false;

            // Cập nhật các trường nếu chúng được cung cấp trong request
            if (request.CouponCode != null && coupon.CouponCode != request.CouponCode)
            {
                var exists = await _couponRepository.GetOneAsync(c => c.CouponCode == request.CouponCode && c.Id != id);
                if (exists != null)
                {
                    return new BaseResponseDTO<CouponResponseDTO>
                    {
                        Status = 400,
                        Message = "Coupon code already exists",
                    };
                }
                coupon.CouponCode = request.CouponCode;
                hasChanges = true;
            }
            if (request.CouponName != null) { coupon.CouponName = request.CouponName; hasChanges = true; }
            if (request.Description != null) { coupon.Description = request.Description; hasChanges = true; }
            if (request.CouponType != null) { coupon.CouponType = request.CouponType; hasChanges = true; }
            if (request.DiscountValue.HasValue) { coupon.DiscountValue = request.DiscountValue.Value; hasChanges = true; }
            if (request.MinOrderAmount.HasValue) { coupon.MinOrderAmount = request.MinOrderAmount.Value; hasChanges = true; }
            if (request.MaxDiscountAmount.HasValue) { coupon.MaxDiscountAmount = request.MaxDiscountAmount.Value; hasChanges = true; }
            if (request.UsageLimit.HasValue) { coupon.UsageLimit = request.UsageLimit.Value; hasChanges = true; }
            if (request.UsageLimitPerUser.HasValue) { coupon.UsageLimitPerUser = request.UsageLimitPerUser.Value; hasChanges = true; }
            if (request.ValidFrom.HasValue) { coupon.ValidFrom = request.ValidFrom.Value; hasChanges = true; }
            if (request.ValidTo.HasValue) { coupon.ValidTo = request.ValidTo.Value; hasChanges = true; }
            if (request.IsActive.HasValue) { coupon.IsActive = request.IsActive.Value; hasChanges = true; }


            if (hasChanges)
            {
                coupon.UpdatedAt = DateTime.UtcNow;
                await _couponRepository.UpdateAsync(coupon);
                await _couponRepository.SaveChangesAsync();
            }

            var dto = _converter.ToDTO(coupon);
            return new BaseResponseDTO<CouponResponseDTO>
            {
                Status = 200,
                Message = "Coupon updated successfully",
                Data = dto
            };
        }
    }
}
