using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Application.Cloudinary
{
    public class FileService : IFileService
    {
        private readonly CloudinaryDotNet.Cloudinary _cloudinary;
        private readonly IRepository<Domain.Models.File> _fileRepository;

        public FileService(IOptions<CloudinarySettings> config, IRepository<Domain.Models.File> fileRepository)
        {
            var account = new Account(
                config.Value.CloudName,
                config.Value.ApiKey,
                config.Value.ApiSecret
            );
            _cloudinary = new CloudinaryDotNet.Cloudinary(account);
            _fileRepository = fileRepository;
        }

        public async Task<string> UploadImageAsync(IFormFile Image, Guid Id)
        {
            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    await Image.OpenReadStream().CopyToAsync(memoryStream);
                    var imageBytes = memoryStream.ToArray();
                    var stream = new MemoryStream(imageBytes);
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(Image.FileName, stream)
                    };
                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                    var file = new Domain.Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileName = Image.FileName,
                        FileSize = uploadResult.Bytes,
                        FilePath = uploadResult.SecureUrl.ToString(),
                        CreatedAt = DateTime.UtcNow,
                        UploadedBy = Id,
                        FileType = uploadResult.Format
                    };
                    await _fileRepository.AddAsync(file);
                    await _fileRepository.SaveChangesAsync();
                    return uploadResult.SecureUrl.ToString();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<string> DeleteImageAsync(string publicId, Guid Id)
        {
            try
            {
                var deletionParams = new DeletionParams(publicId);
                var deletionResult = await _cloudinary.DestroyAsync(deletionParams);
                _fileRepository.DeleteAsync(new Domain.Models.File { Id = Id });
                return deletionResult.Result == "ok" ? "Deleted" : "Failed";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}