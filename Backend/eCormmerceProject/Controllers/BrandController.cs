using Application.IService;
using Domain.RequestDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        // GET api/brand
        [HttpGet]
        public async Task<IActionResult> GetAllBrands()
        {
            var result = await _brandService.GetAllBrandsAsync();
            return StatusCode(result.Status, result);
        }

        // GET api/brand/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrandById(Guid id)
        {
            var result = await _brandService.GetBrandByIdAsync(id);
            return StatusCode(result.Status, result);
        }

        // POST api/brand
        [HttpPost]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandRequestDTO request)
        {
            var result = await _brandService.CreateBrandAsync(request);
            return StatusCode(result.Status, result);
        }

        // PUT api/brand/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(Guid id, [FromBody] UpdateBrandRequestDTO request)
        {
            var result = await _brandService.UpdateBrandAsync(id, request);
            return StatusCode(result.Status, result);
        }

        // DELETE api/brand/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(Guid id)
        {
            var result = await _brandService.DeleteBrandAsync(id); 
            return StatusCode(result.Status, result);
        }

        // POST api/brand/{id}/upload-logo
        [HttpPost("{id}/upload-logo")]
        public async Task<IActionResult> UploadLogo(Guid id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var result = await _brandService.UploadLogoAsync(id, file);
            return StatusCode(result.Status, result);
        }
    }
}
