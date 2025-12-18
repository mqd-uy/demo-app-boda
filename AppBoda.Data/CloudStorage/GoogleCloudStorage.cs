using AppBoda.Application.DTOs;
using AppBoda.Application.Interfaces;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Configuration;

namespace AppBoda.Data.CloudStorage
{
    public class GoogleCloudStorage : IPhotoService
    {
        private readonly GoogleCredential _googleCredential;
        private readonly StorageClient _storageClient;
        private readonly string _bucketName;

        public GoogleCloudStorage(IConfiguration configuration)
        {
            // Obtener la sección de credenciales como JSON
            var credentialsSection = configuration.GetSection("GoogleCloudStorageCredentials");
            var credentialsJson = System.Text.Json.JsonSerializer.Serialize(credentialsSection.GetChildren().ToDictionary(x => x.Key, x => x.Value));
            _googleCredential = GoogleCredential.FromJson(credentialsJson);
            _storageClient = StorageClient.Create(_googleCredential);
            _bucketName = configuration.GetSection("GoogleCloudStorage:GoogleCloudStorageBucket").Value;
        }

        public async Task<ImageData> UploadPhotoAsync(ImageData? imageData)
        {
            if (imageData == null)
                throw new ArgumentNullException(nameof(imageData));

            imageData.Content.Position = 0;
            var dataObject = await _storageClient.UploadObjectAsync(
                _bucketName,
                CompleteFileName(imageData.FileName, imageData.ContentType),
                imageData.ContentType,
                imageData.Content
            );
            imageData.Url = dataObject.MediaLink;
            imageData.FileName = dataObject.Name;
            return imageData;
        }

        public async Task DeletePhotoAsync(string? storageFileName)
        {
            if (!string.IsNullOrWhiteSpace(storageFileName))
                await _storageClient.DeleteObjectAsync(_bucketName, storageFileName);
        }

        private static string CompleteFileName(string fileName, string contentType)
        {
            if(!contentType.StartsWith("image/"))
                throw new ArgumentException("El tipo de contenido no es una imagen.", nameof(contentType));

            string extension = contentType.Replace("image/", string.Empty);
            string timeStamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            return $"{fileName}-{timeStamp}.{extension}";
        }
    }
}
