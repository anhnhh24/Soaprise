using Application.IService;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;

        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCoupons()
        {
            var result = await _couponService.GetListAsync();
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCouponById(Guid id)
        {
            var result = await _couponService.GetByIdAsync(id);
            return StatusCode(result.Status, result);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetCouponByCode(string code)
        {
            var result = await _couponService.GetByCodeAsync(code);
            return StatusCode(result.Status, result);
        }

        [HttpPost]
        public async Task<IActionResult> AddCoupon([FromBody] CreateCouponRequestDTO request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 400,
                    Message = "Invalid request",
                });
            }

            var result = await _couponService.AddAsync(request);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoupon(Guid id, [FromBody] UpdateCouponRequestDTO request)
        {
            if (request == null)
            {
                return BadRequest(new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 400,
                    Message = "Invalid request",
                });
            }

            var result = await _couponService.UpdateAsync(id, request);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoupon(Guid id)
        {
            var result = await _couponService.DeleteAsync(id);
            return StatusCode(result.Status, result);
        }
    }
}
