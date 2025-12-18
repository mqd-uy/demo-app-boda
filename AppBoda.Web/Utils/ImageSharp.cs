using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace AppBoda.Web.Utils
{
    public static class ImageSharp
    {
        public static async Task<Stream> ReducirImagen(IFormFile fotoPerfil,int quality, int maxSize)
        {
            using var imageStream = fotoPerfil.OpenReadStream();
            using var imageSharp = await Image.LoadAsync(imageStream);

            var outputStream = new MemoryStream();

            // Comprimir la imagen ajustando la calidad
            imageSharp.Mutate(x => x.Resize(new ResizeOptions
            {
                Mode = ResizeMode.Max,
                Size = new Size(maxSize, maxSize) // Ajustar al tamaño máximo permitido
            }));

            await imageSharp.SaveAsJpegAsync(outputStream, new JpegEncoder { Quality = quality });

            outputStream.Seek(0, SeekOrigin.Begin); // Reiniciar el stream para su uso posterior
            return outputStream;
        }
    }
}
