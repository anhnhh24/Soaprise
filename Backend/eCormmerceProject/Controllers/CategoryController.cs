using Application.IService;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _cateService;

        public CategoryController(ICategoryService cateService)
        {
            _cateService = cateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _cateService.GetListAsync();
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            var result = await _cateService.GetByIdAsync(id);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var result = await _cateService.DeleteAsync(id);
            return StatusCode(result.Status, result);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CategoryResponseDTO request)
        {
            if (request == null)
                return BadRequest(new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 400,
                    Message = "Invalid request",
                    Data = null
                });

            var result = await _cateService.AddAsync(request);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryRequestDTO request)
        {
            if (request == null)
                return BadRequest(new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 400,
                    Message = "Invalid request",
                    Data = null
                });

            var result = await _cateService.UpdateAsync(id, request);
            return StatusCode(result.Status, result);
        }
    }
}
