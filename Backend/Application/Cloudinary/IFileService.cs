using Microsoft.AspNetCore.Http;

namespace Application.Cloudinary
{
    public interface IFileService
    {
        Task<string> UploadImageAsync(IFormFile Image, Guid Id);
        Task<string> DeleteImageAsync(string publicId, Guid Id);
    }
}
