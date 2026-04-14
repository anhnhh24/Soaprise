using Application.Cloudinary;
using Application.IService;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static System.Net.Mime.MediaTypeNames;
using File = Domain.Models.File;
namespace Application.Service;

public class ProductService(
    IRepository<Product> repository,
    IConverter<Product, ProductResponseDto> converter,
    IConverter<Product, CreateProductRequestDto> createConverter,
    IRepository<File> fileRepository,
    IFileService fileService) : IProductService
{
    private readonly IRepository<Product> _repository = repository;
    private readonly IConverter<Product, ProductResponseDto> _converter = converter;
    private readonly IConverter<Product, CreateProductRequestDto> _createConverter = createConverter;
    private readonly IRepository<File> _fileRepository = fileRepository;
    private readonly IFileService _fileService = fileService;

    public async Task<BaseResponseDTO<ProductResponseDto>> CreateProductAsync(CreateProductRequestDto request)
    {
        try
        {
            var existingSku = await _repository.GetOneAsync(p => p.Sku == request.Sku);
            if (existingSku != null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 400,
                    Message = "SKU already exists.",
                    Data = null
                };
            }

            var newProduct = _createConverter.ToModel(request);
            newProduct.Id = Guid.NewGuid();
            newProduct.CreatedAt = DateTime.UtcNow;

            await _repository.AddAsync(newProduct);

            var createdProduct = await _repository.GetOneAsync(
                filter: p => p.Id == newProduct.Id,
                include: q => q.Include(p => p.Category)
                    .Include(p => p.Brand)
            );

            if (createdProduct == null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 500,
                    Message = "Failed to retrieve created product.",
                    Data = null
                };
            }

            var productResponseDto = _converter.ToDTO(createdProduct);

            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 201,
                Message = "Product created successfully.",
                Data = productResponseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

    public async Task<BaseResponseDTO<ProductResponseDto>> GetProductByIdAsync(Guid id)
    {
        try
        {
            var product = await _repository.GetOneAsync(
                filter: p => p.Id == id,
                include: q => q.Include(p => p.Category)
                    .Include(p => p.Brand)
            );

            if (product == null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 404,
                    Message = "Product not found.",
                    Data = null
                };
            }

            var image = await _fileRepository.GetListAsync(f => f.UploadedBy == product.Id);

            var productResponseDto = _converter.ToDTO(product);

            if (image != null)
            {
                productResponseDto.ImageUrl = image.Select(f => new FileDTO
                {
                    Id = f.Id,
                    FileName = f.FileName,
                    FilePath = f.FilePath,
                    FileType = f.FileType,
                    FileSize = f.FileSize,
                    UploadedBy = f.UploadedBy,
                    CreatedAt = f.CreatedAt
                }).ToList();
            }

            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 200,
                Message = "Product retrieved successfully.",
                Data = productResponseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

    public async Task<BaseResponseDTO<ProductResponseDto>> UpdateProductAsync(Guid id, UpdateProductRequestDto request)
    {
        try
        {
            var existingProduct = await _repository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 404,
                    Message = "Product not found.",
                    Data = null
                };
            }

            var existingSku = await _repository.GetOneAsync(p => p.Sku == request.Sku && p.Id != id);
            if (existingSku != null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 400,
                    Message = "SKU already exists.",
                    Data = null
                };
            }

            existingProduct.Name = request.Name;
            existingProduct.Description = request.Description;
            existingProduct.ShortDescription = request.ShortDescription;
            existingProduct.Sku = request.Sku;
            existingProduct.CategoryId = request.CategoryId;
            existingProduct.BrandId = request.BrandId;
            existingProduct.MinPrice = request.MinPrice;
            existingProduct.MaxPrice = request.MaxPrice;
            existingProduct.Weight = request.Weight;
            existingProduct.Ingredients = request.Ingredients;
            existingProduct.HowToUse = request.HowToUse;
            existingProduct.IsActive = request.IsActive;
            existingProduct.IsFeatured = request.IsFeatured;
            existingProduct.IsNewArrival = request.IsNewArrival;
            existingProduct.IsBestSeller = request.IsBestSeller;
            existingProduct.TotalStock = request.TotalStock;
            existingProduct.MetaTitle = request.MetaTitle;
            existingProduct.MetaDescription = request.MetaDescription;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(existingProduct);

            var updatedProduct = await _repository.GetOneAsync(
                filter: p => p.Id == id,
                include: q => q.Include(p => p.Category)
                    .Include(p => p.Brand)
            );

            if (updatedProduct == null)
            {
                return new BaseResponseDTO<ProductResponseDto>
                {
                    Status = 500,
                    Message = "Failed to retrieve updated product.",
                    Data = null
                };
            }

            var productResponseDto = _converter.ToDTO(updatedProduct);

            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 200,
                Message = "Product updated successfully.",
                Data = productResponseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductResponseDto>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

    public async Task<BaseResponseDTO<bool>> DeleteProductAsync(Guid id)
    {
        try
        {
            var existingProduct = await _repository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "Product not found.",
                    Data = false
                };
            }

            existingProduct.IsActive = false;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(existingProduct);

            return new BaseResponseDTO<bool>
            {
                Status = 200,
                Message = "Product deactivated successfully.",
                Data = true
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<bool>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = false
            };
        }
    }

    public async Task<BaseResponseDTO<ProductListWithTotalDto>> GetAllProductsAsync(PageRequestDto request)
    {
        try
        {
            var totalCounts = await _repository.GetCount();
            var products = await _repository.GetListAsync(
                orderBy: q => q.OrderByDescending(p => p.CreatedAt),
                include: q => q.Include(p => p.Category)
                    .Include(p => p.Brand),
                pageSize: request.PageSize,
                pageNumber: request.PageNumber
            );
            var productIds = products.Select(p => p.Id).ToList();
            var images = await _fileRepository.GetListAsync(
                filter: f => f.UploadedBy.HasValue && productIds.Contains(f.UploadedBy.Value)
            );

            var productsResponseDto = products.Select(product =>
            {
                var productDto = _converter.ToDTO(product);
                var productImage = images.FirstOrDefault(img => img.UploadedBy == product.Id);
                productDto.ImageUrl = productImage != null
                    ? new List<FileDTO>
                    {
                    new FileDTO
                    {
                        Id = productImage.Id,
                        FileName = productImage.FileName,
                        FilePath = productImage.FilePath,
                        FileType = productImage.FileType,
                        FileSize = productImage.FileSize,
                        UploadedBy = productImage.UploadedBy,
                        CreatedAt = productImage.CreatedAt
                    }
                    }
                    : new List<FileDTO>();
                return productDto;
            }).ToList();

            return new BaseResponseDTO<ProductListWithTotalDto>
            {
                Status = 200,
                Message = productsResponseDto.Any() ? "Products retrieved successfully." : "No products found.",
                Data = new ProductListWithTotalDto
                {
                    Products = productsResponseDto,
                    TotalCounts = totalCounts
                }
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductListWithTotalDto>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }


    public async Task<BaseResponseDTO<IEnumerable<ProductResponseDto>>> GetFilteredProductsAsync(
        ProductFilterRequestDto filterRequest, PageRequestDto pageRequest)
    {
        try
        {
            Expression<Func<Product, bool>>? filter = null;

            if (!string.IsNullOrEmpty(filterRequest.Name) || filterRequest.CategoryId.HasValue ||
                filterRequest.BrandId.HasValue || filterRequest.MinPrice.HasValue ||
                filterRequest.MaxPrice.HasValue || filterRequest.IsActive.HasValue ||
                filterRequest.IsFeatured.HasValue || filterRequest.IsBestSeller.HasValue)
            {
                filter = p =>
                    (string.IsNullOrEmpty(filterRequest.Name) || EF.Functions.Like(p.Name, $"%{filterRequest.Name}%")) &&
                    (!filterRequest.CategoryId.HasValue || p.CategoryId == filterRequest.CategoryId) &&
                    (!filterRequest.BrandId.HasValue || p.BrandId == filterRequest.BrandId) &&
                    (!filterRequest.MinPrice.HasValue || (p.MinPrice.HasValue && p.MinPrice >= filterRequest.MinPrice)) &&
                    (!filterRequest.MaxPrice.HasValue || (p.MaxPrice.HasValue && p.MaxPrice <= filterRequest.MaxPrice)) &&
                    (!filterRequest.IsActive.HasValue || (p.IsActive.HasValue && p.IsActive == filterRequest.IsActive)) &&
                    (!filterRequest.IsFeatured.HasValue || p.IsFeatured == filterRequest.IsFeatured) &&
                    (!filterRequest.IsBestSeller.HasValue || p.IsBestSeller == filterRequest.IsBestSeller);
            }

            var products = await _repository.GetListAsync(
                filter: filter,
                orderBy: q => q.OrderByDescending(p => p.CreatedAt),
                include: q => q.Include(p => p.Category)
                    .Include(p => p.Brand),
                pageSize: pageRequest.PageSize,
                pageNumber: pageRequest.PageNumber
            );

            var productsResponseDto = _converter.ToListDTO(products);

            return new BaseResponseDTO<IEnumerable<ProductResponseDto>>
            {
                Status = 200,
                Message = "Filtered products retrieved successfully.",
                Data = productsResponseDto
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<IEnumerable<ProductResponseDto>>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

    public async Task<BaseResponseDTO<string>> UploadProductImageAsync(Guid productId, IFormFile image)
    {
        try
        {
            var product = await _repository.GetByIdAsync(productId);
            if (product == null)
            {
                return new BaseResponseDTO<string>
                {
                    Status = 404,
                    Message = "Product not found.",
                    Data = null
                };
            }
            var imageUrl = await _fileService.UploadImageAsync(image, product.Id);
            if (imageUrl != null)
            {
                return new BaseResponseDTO<string>
                {
                    Status = 200,
                    Message = "Product image uploaded successfully.",
                    Data = null
                };
            }
            else
            {
                return new BaseResponseDTO<string>
                {
                    Status = 500,
                    Message = "Failed to upload product image.",
                    Data = null
                };
            }
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<string>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

    public async Task<BaseResponseDTO<ProductListWithTotalDto>> FilterByBrandAndCategoryIdAsync(Guid? brandId, Guid? categoryId)
    {
        try
        {
            Expression<Func<Product, bool>> filter = p =>
                (!brandId.HasValue || p.BrandId == brandId) &&
                (!categoryId.HasValue || p.CategoryId == categoryId);

            var products = await _repository.GetListAsync(
                filter: filter,
                orderBy: q => q.OrderByDescending(p => p.CreatedAt),
                include: q => q.Include(p => p.Category)
                               .Include(p => p.Brand)
            );

            var productIds = products.Select(p => p.Id).ToList();
            var images = await _fileRepository.GetListAsync(
                filter: f => f.UploadedBy.HasValue && productIds.Contains(f.UploadedBy.Value)
            );

            var productsResponseDto = products.Select(product =>
            {
                var productDto = _converter.ToDTO(product);
                var productImage = images.FirstOrDefault(img => img.UploadedBy == product.Id);
                productDto.ImageUrl = productImage != null
                    ? new List<FileDTO>
                    {
                        new FileDTO
                        {
                            Id = productImage.Id,
                            FileName = productImage.FileName,
                            FilePath = productImage.FilePath,
                            FileType = productImage.FileType,
                            FileSize = productImage.FileSize,
                            UploadedBy = productImage.UploadedBy,
                            CreatedAt = productImage.CreatedAt
                        }
                    }
                    : new List<FileDTO>();
                return productDto;
            }).ToList();

            var totalCounts = productsResponseDto.Count();
            return new BaseResponseDTO<ProductListWithTotalDto>
            {
                Status = 200,
                Message = "Filtered products retrieved successfully.",
                Data = new ProductListWithTotalDto
                {
                    Products = productsResponseDto,
                    TotalCounts = totalCounts
                }
            };
        }
        catch (Exception e)
        {
            return new BaseResponseDTO<ProductListWithTotalDto>
            {
                Status = 500,
                Message = $"Internal server error: {e.Message}",
                Data = null
            };
        }
    }

}