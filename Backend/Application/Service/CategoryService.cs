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
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _cateRepository;
        private readonly IConverter<Category, CategoryResponseDTO> _converter;
        private readonly IRepository<File> _fileRepository;
        private readonly IFileService _fileService;

        public CategoryService(
            IRepository<Category> cateRepository,
            IConverter<Category, CategoryResponseDTO> converter,
            IRepository<File> fileRepository,
            IFileService fileService)
        {
            _cateRepository = cateRepository;
            _converter = converter;
            _fileRepository = fileRepository;
            _fileService = fileService;
        }

        public async Task<BaseResponseDTO<CategoryResponseDTO>> AddAsync(CategoryResponseDTO category)
        {
            var exists = await _cateRepository.GetOneAsync(c => c.Name == category.Name);
            if (exists != null)
            {
                return new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 400,
                    Message = "Category name already exists",
                    Data = null
                };
            }

            var cate = new Category
            {
                Id = Guid.NewGuid(),
                Name = category.Name,
                Description = category.Description,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive,
                IsFeatured = category.IsFeatured,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _cateRepository.AddAsync(cate);
            await _cateRepository.SaveChangesAsync();

            var dto = _converter.ToDTO(cate);
            return new BaseResponseDTO<CategoryResponseDTO>
            {
                Status = 201,
                Message = "Category created successfully",
                Data = dto
            };
        }

        public async Task<BaseResponseDTO<bool>> DeleteAsync(Guid id)
        {
            var brand = await _cateRepository.GetByIdAsync(id);
            if (brand == null)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "Category not found",
                    Data = false
                };
            }

            await _cateRepository.DeleteAsync(brand);
            await _cateRepository.SaveChangesAsync();

            return new BaseResponseDTO<bool>
            {
                Status = 200,
                Message = "Category deleted successfully",
                Data = true
            };
        }

        public async Task<BaseResponseDTO<CategoryResponseDTO>> GetByIdAsync(Guid id)
        {
            var result = await _cateRepository.GetByIdAsync(id);
            if (result == null)
            {
                return new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 404,
                    Message = "Category not found",
                    Data = null
                };
            }

            var responseDto = _converter.ToDTO(result);
            return new BaseResponseDTO<CategoryResponseDTO>
            {
                Status = 200,
                Message = "Success",
                Data = responseDto
            };
        }
        public async Task<BaseResponseDTO<IEnumerable<CategoryResponseDTO>>> GetListAsync()
        {
            var categories = await _cateRepository.GetListAsync();
            var dtoList = _converter.ToListDTO(categories);

            return new BaseResponseDTO<IEnumerable<CategoryResponseDTO>>
            {
                Status = 200,
                Message = "Lấy danh sách brand thành công",
                Data = dtoList
            };
        }

        public async Task<BaseResponseDTO<CategoryResponseDTO>> UpdateAsync(Guid id, UpdateCategoryRequestDTO request)
        {
            var category = await _cateRepository.GetByIdAsync(id);
            if (category == null)
            {
                return new BaseResponseDTO<CategoryResponseDTO>
                {
                    Status = 404,
                    Message = "Category not found",
                    Data = null
                };
            }

            // Biến để theo dõi xem có thay đổi nào không
            bool hasChanges = false;

            // Chỉ cập nhật các trường được cung cấp giá trị trong request
            if (request.Name != null)
            {
                category.Name = request.Name;
                hasChanges = true;
            }

            if (request.Description != null)
            {
                category.Description = request.Description;
                hasChanges = true;
            }

            // DÙNG .HasValue cho các kiểu giá trị nullable (int?, bool?, Guid?, DateTime?)
            if (request.SortOrder.HasValue)
            {
                category.SortOrder = request.SortOrder.Value;
                hasChanges = true;
            }

            if (request.IsActive.HasValue)
            {
                category.IsActive = request.IsActive.Value;
                hasChanges = true;
            }

            if (request.IsFeatured.HasValue)
            {
                category.IsFeatured = request.IsFeatured.Value;
                hasChanges = true;
            }

            // Chỉ cập nhật thời gian và lưu vào DB nếu có thay đổi
            if (hasChanges)
            {
                category.UpdatedAt = DateTime.UtcNow;
                await _cateRepository.UpdateAsync(category);
                await _cateRepository.SaveChangesAsync();
            }

            var responseDto = _converter.ToDTO(category);
            return new BaseResponseDTO<CategoryResponseDTO>
            {
                Status = 200,
                Message = "Category updated successfully",
                Data = responseDto
            };
        }
    }
}
