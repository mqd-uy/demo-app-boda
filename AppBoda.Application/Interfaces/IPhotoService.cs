using AppBoda.Application.DTOs;

namespace AppBoda.Application.Interfaces
{
    public interface IPhotoService
    {
        Task<ImageData> UploadPhotoAsync(ImageData? imageData);
        Task DeletePhotoAsync(string? fileName);
    }
}
