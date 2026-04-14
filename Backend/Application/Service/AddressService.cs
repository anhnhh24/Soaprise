using Application.IService;
using Domain.Models;
using Domain.ResponseDTO;
using Infrastructure.Repository;

namespace Application.Service
{
    public class AddressService : IAddressService
    {
        private readonly IRepository<Ward> _wardRepository;
        private readonly IRepository<Province> _provinceRepository;
        public AddressService(IRepository<Province> provinceRepository, IRepository<Ward> wardRepository)
        {
            _provinceRepository = provinceRepository;
            _wardRepository = wardRepository;
        }

        public async Task<BaseResponseDTO<IEnumerable<WardDTO>>> GetWardsByProvinceAsync(string Code)
        {
            try
            {
                var wards = await _wardRepository.GetListAsyncUntracked<WardDTO>(
                                                  filter: w => w.ProvinceCode == Code,
                                                     selector: p => new WardDTO
                                                     {
                                                         Code = p.Code,
                                                         Name = p.Name
                                                     }
                                             );

                return new BaseResponseDTO<IEnumerable<WardDTO>>
                {
                    Status = 200,
                    Message = "Lấy danh sách tỉnh/thành phố và quận/huyện thành công",
                    Data = wards
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<IEnumerable<WardDTO>>
                {
                    Status = 200,
                    Message = ex.Message,
                    Data = null
                };
            }
        }

        public async Task<BaseResponseDTO<IEnumerable<ProvinceDTO>>> GetAllProvinceAsync()
        {
            try
            {
                var provinces = await _provinceRepository.GetListAsyncUntracked<ProvinceDTO>(
                    selector: p => new ProvinceDTO
                    {
                        Code = p.Code,
                        Name = p.Name
                    });
                return new BaseResponseDTO<IEnumerable<ProvinceDTO>>
                {
                    Status = 200,
                    Message = "Lấy danh sách tỉnh/thành phố thành công",
                    Data = provinces.ToList()
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<IEnumerable<ProvinceDTO>>
                {
                    Status = 200,
                    Message = ex.Message,
                    Data = null
                };
            }
        }
    }
}
