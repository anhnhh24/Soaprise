using Application.Cloudinary;
using Application.IService;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using File = Domain.Models.File;
namespace Application.Service
{
    public class BrandService : IBrandService
    {
        private readonly IRepository<Brand> _repository;
        private readonly IConverter<Brand, BrandResponseDTO> _converter;
        private readonly IRepository<File> _fileRepository;
        private readonly IFileService _fileService;

        public BrandService(
            IRepository<Brand> repository,
            IConverter<Brand, BrandResponseDTO> converter,
            IRepository<File> fileRepository,
            IFileService fileService)
        {
            _repository = repository;
            _converter = converter;
            _fileRepository = fileRepository;
            _fileService = fileService;
        }

        public async Task<BaseResponseDTO<IEnumerable<BrandResponseDTO>>> GetAllBrandsAsync()
        {
            var brands = await _repository.GetListAsync();
            var dtoList = _converter.ToListDTO(brands);

            return new BaseResponseDTO<IEnumerable<BrandResponseDTO>>
            {
                Status = 200,
                Message = "Lấy danh sách brand thành công",
                Data = dtoList
            };
        }

        public async Task<BaseResponseDTO<BrandResponseDTO>> CreateBrandAsync(CreateBrandRequestDTO request)
        {
            var exists = await _repository.GetOneAsync(b => b.Name == request.Name);
            if (exists != null)
            {
                return new BaseResponseDTO<BrandResponseDTO>
                {
                    Status = 400,
                    Message = "Brand name already exists",
                    Data = null
                };
            }

            var brand = new Brand
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Country = request.Country,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(brand);
            await _repository.SaveChangesAsync();

            var dto = _converter.ToDTO(brand);
            return new BaseResponseDTO<BrandResponseDTO>
            {
                Status = 201,
                Message = "Brand created successfully",
                Data = dto
            };
        }

        public async Task<BaseResponseDTO<BrandResponseDTO>> GetBrandByIdAsync(Guid id)
        {
            var brand = await _repository.GetByIdAsync(id);
            if (brand == null)
            {
                return new BaseResponseDTO<BrandResponseDTO>
                {
                    Status = 404,
                    Message = "Brand not found",
                    Data = null
                };
            }

            var responseDto = _converter.ToDTO(brand);
            return new BaseResponseDTO<BrandResponseDTO>
            {
                Status = 200,
                Message = "Success",
                Data = responseDto
            };
        }

        public async Task<BaseResponseDTO<BrandResponseDTO>> UpdateBrandAsync(Guid id, UpdateBrandRequestDTO request)
        {
            var brand = await _repository.GetByIdAsync(id);
            if (brand == null)
            {
                return new BaseResponseDTO<BrandResponseDTO>
                {
                    Status = 404,
                    Message = "Brand not found",
                    Data = null
                };
            }

            brand.Name = request.Name;
            brand.Description = request.Description;
            brand.Country = request.Country;
            brand.IsActive = request.IsActive;
            brand.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(brand);
            await _repository.SaveChangesAsync();

            var responseDto = _converter.ToDTO(brand);
            return new BaseResponseDTO<BrandResponseDTO>
            {
                Status = 200,
                Message = "Brand updated successfully",
                Data = responseDto
            };
        }

        public async Task<BaseResponseDTO<bool>> DeleteBrandAsync(Guid id)
        {
            var brand = await _repository.GetByIdAsync(id);
            if (brand == null)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "Brand not found",
                    Data = false
                };
            }

            await _repository.DeleteAsync(brand);
            await _repository.SaveChangesAsync();

            return new BaseResponseDTO<bool>
            {
                Status = 200,
                Message = "Brand deleted successfully",
                Data = true
            };
        }

        public async Task<BaseResponseDTO<string>> UploadLogoAsync(Guid brandId, IFormFile logo)
        {
            try
            {
                var brand = await _repository.GetByIdAsync(brandId);
                if (brand == null)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 404,
                        Message = "Brand not found",
                        Data = null
                    };
                }

              
                var oldLogo = await _fileRepository.GetOneAsyncUntracked<File>(f => f.UploadedBy == brand.Id);
                if (oldLogo != null)
                {
                    await _fileService.DeleteImageAsync(oldLogo.FilePath, oldLogo.Id);
                }

               
                var logoUrl = await _fileService.UploadImageAsync(logo, brand.Id);
                if (logoUrl == null)
                {
                    return new BaseResponseDTO<string>
                    {
                        Status = 500,
                        Message = "Failed to upload brand logo.",
                        Data = null
                    };
                }

                return new BaseResponseDTO<string>
                {
                    Status = 200,
                    Message = "Brand logo uploaded successfully.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<string>
                {
                    Status = 500,
                    Message = $"Error: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}

