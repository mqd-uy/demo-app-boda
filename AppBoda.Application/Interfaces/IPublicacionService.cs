using AppBoda.Application.DTOs;
using AppBoda.Domain.Entities;

namespace AppBoda.Application.Interfaces
{
    public interface IPublicacionService
    {
        Task<Publicacion> ObtenerPublicacionPorIdAsync(int idPublicacion);
        Task<IEnumerable<Publicacion>> ObtenerTodasLasPublicacionesAsync();
        Task<IEnumerable<Publicacion>> ObtenerPublicacionesPorAutorAsync(int idAutor);
        Task<IEnumerable<Publicacion>> ObtenerPublicacionesPorFiltroAsync(Func<Publicacion, bool> filtro);
        Task<Comentario> ObtenerComentarioPorIdAsync(int idComentario);
        Task<Publicacion> CrearPublicacionAsync(int idAutor, string contenido, ImageData foto);
        Task ActualizarContenidoPublicacionAsync(int idPublicacion, string nuevoContenido);
        Task ActualizarFotoPublicacionAsync(int idPublicacion, ImageData nuevaFoto);
        Task AgregarComentarioAsync(int idPublicacion, int idUsuario, string texto);
        Task EditarComentarioAsync(int idPublicacion, int idComentario, string nuevoTexto);
        Task EliminarPublicacionAsync(int idPublicacion);
        Task EliminarComentarioAsync(int idPublicacion, int idComentario);
        Task AgregarReaccionAsync(int idPublicacion, int idUsuario, int idTipo);
        Task AgregarReaccionAComentarioAsync(int idPublicacion, int idComentario, int idUsuario, int idTipo);
    }
}
