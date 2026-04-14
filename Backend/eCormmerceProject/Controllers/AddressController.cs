using Application.IService;
using Domain.ResponseDTO;
using Microsoft.AspNetCore.Mvc;

namespace eCormmerceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;
        public AddressController(IAddressService addressService) 
        {
            _addressService = addressService;
        }
        [HttpGet()]
        public async Task<BaseResponseDTO<IEnumerable<ProvinceDTO>>> GetAllProvinceAsync()
        {
            var response = await _addressService.GetAllProvinceAsync();
            return response;
        }
        [HttpGet("{Code}")]
        public async Task<BaseResponseDTO<IEnumerable<WardDTO>>> GetWardsByProvinceAsync(string Code)
        {
            var response = await _addressService.GetWardsByProvinceAsync(Code);
            return response;
        }
    }
}
