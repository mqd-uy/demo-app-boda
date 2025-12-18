namespace AppBoda.Application.DTOs
{
    public class ImageData
    {
        public string FileName { get; set; } = string.Empty; // Nombre original o propuesto del archivo
        public string ContentType { get; set; } = string.Empty; // Tipo MIME, p.ej. "image/jpeg"
        public Stream Content { get; set; } // Contenido de la imagen como Stream
        public string? Url { get; set; } = string.Empty; // URL del archivo subido (devuelta por el almacenamiento)

        public ImageData(string fileName, string contentType, Stream content)
        {
            FileName = fileName;
            ContentType = contentType;
            Content = content;
        }
    }
}
